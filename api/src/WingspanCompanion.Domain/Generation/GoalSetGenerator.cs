using System.Security.Cryptography;
using WingspanCompanion.Domain.Catalog;

namespace WingspanCompanion.Domain.Generation;

/// <summary>Generates balanced sets of four goals (SPEC §5.2).</summary>
public sealed class GoalSetGenerator
{
    public const int Rounds = 4;

    private const int Tries = 200;

    // Sorted, so the order goals are loaded in can't change what a seed produces.
    private readonly Goal[] _catalog;

    public GoalSetGenerator(IEnumerable<Goal> catalog) =>
        _catalog = [.. catalog.OrderBy(goal => goal.Id, StringComparer.Ordinal)];

    public GoalSet Generate(GoalSetRequest request)
    {
        CheckRequest(request);

        var locked = ResolveLocked(request);
        var openRounds = Enumerable.Range(1, Rounds).Where(round => !locked.ContainsKey(round)).ToArray();
        var seed = request.Seed ?? RandomNumberGenerator.GetInt32(int.MaxValue);

        Goal[] kept = [.. locked.Values];
        var candidates = FindCandidates(request, kept, openRounds.Length);
        var random = new SeededRandom(seed);

        Goal[] best = [];
        var bestScore = int.MinValue;

        for (var i = 0; i < Tries; i++)
        {
            random.Shuffle(candidates);
            var drawn = (request.Mode == GameMode.Duet
                            ? DrawDuet(candidates, kept, openRounds.Length, request.DuetGoals, random)
                            : null)
                        ?? Draw(candidates, kept, openRounds.Length)!;
            var score = GoalSetScorer.Score([.. kept, .. drawn], request);

            if (score <= bestScore)
                continue;

            (best, bestScore) = (drawn, score);
        }

        if (request.ArrangeByDifficulty)
            best = [.. best.OrderBy(GoalSetScorer.DifficultyOf)];

        var byRound = new Dictionary<int, Goal>(locked);
        foreach (var (round, goal) in openRounds.Zip(best))
            byRound[round] = goal;

        return new GoalSet([.. Enumerable.Range(1, Rounds).Select(round => byRound[round])], seed);
    }

    private static void CheckRequest(GoalSetRequest request)
    {
        if (request.Mode == GameMode.Standard && request.Side is null)
            throw new GoalGenerationException("Choose a goal board side for a standard game.");

        if (request.Mode == GameMode.Duet && request.Side is not null)
            throw new GoalGenerationException("Duet games don't use a goal board side.");

        if (request.Sets.FirstOrDefault(set => !Vocabulary.Sets.Contains(set)) is { } unknownSet)
            throw new GoalGenerationException($"Unknown set '{unknownSet}'.");

        if (request.Modules.FirstOrDefault(module => !Vocabulary.Modules.ContainsKey(module)) is { } unknownModule)
            throw new GoalGenerationException($"Unknown module '{unknownModule}'.");

        if (request.DuetGoals is < 0 or > Rounds)
            throw new GoalGenerationException($"The number of duet goals must be from 0 to {Rounds}.");

        if (request.Locked.Keys.Any(round => round is < 1 or > Rounds))
            throw new GoalGenerationException($"Locked rounds must be from 1 to {Rounds}.");
    }

    private Dictionary<int, Goal> ResolveLocked(GoalSetRequest request)
    {
        var locked = new Dictionary<int, Goal>();

        foreach (var (round, id) in request.Locked.OrderBy(entry => entry.Key))
        {
            var goal = _catalog.FirstOrDefault(goal => goal.Id == id)
                       ?? throw new GoalGenerationException($"Unknown goal '{id}'.");

            if (!IsPlayable(goal, request))
                throw new GoalGenerationException($"The goal '{id}' can't be used in this game.");

            if (locked.Values.FirstOrDefault(other => Clash(goal, other)) is { } other)
                throw new GoalGenerationException($"The goals '{other.Id}' and '{id}' are too alike to lock together.");

            locked[round] = goal;
        }

        return locked;
    }

    /// <summary>Hard rule 1: the goal is ready for use and works in this game.</summary>
    private static bool IsPlayable(Goal goal, GoalSetRequest request) =>
        goal is { Status: GoalStatus.Approved, NeedsReview: false }
        && goal.Modes.Contains(request.Mode)
        && goal.RequiresSets.All(request.Sets.Contains)
        && goal.RequiresModules.All(request.Modules.Contains)
        // The duet board ranks players the way the green side does.
        && (goal.IsDuetOnly || goal.ScoringSides.Contains(request.Side ?? BoardSide.Green));

    /// <summary>Hard rules 2 and 3.</summary>
    private static bool Clash(Goal a, Goal b) =>
        a.Category == b.Category || a.SimilarityGroup == b.SimilarityGroup;

    /// <summary>The goals that can fill the open rounds, with as many exclusions honored as possible.</summary>
    private Goal[] FindCandidates(GoalSetRequest request, Goal[] kept, int count)
    {
        var drawable = _catalog
            .Where(goal => IsPlayable(goal, request)
                           && request.Sources.Contains(goal.Source.Type)
                           && (request.AllowNoGoal || goal.SimilarityGroup != Vocabulary.NoGoalGroup)
                           && !kept.Any(other => Clash(goal, other)))
            .ToArray();

        // Exclusions that can't affect the draw are skipped, so a long history costs nothing extra.
        var drawableIds = drawable.Select(goal => goal.Id).ToHashSet();
        var exclude = request.Exclude.Where(drawableIds.Contains).Distinct().ToList();

        while (true)
        {
            var candidates = drawable.Where(goal => !exclude.Contains(goal.Id)).ToArray();

            // Goals sharing a category and group are interchangeable here, so one of each is enough.
            var distinct = candidates.DistinctBy(goal => (goal.Category, goal.SimilarityGroup)).ToArray();

            if (Draw(distinct, kept, count) is not null)
                return candidates;

            if (exclude.Count == 0)
                throw new GoalGenerationException("Not enough different goals fit these choices.");

            exclude.RemoveAt(exclude.Count - 1);
        }
    }

    /// <summary>
    /// Draws exactly the number of duet-token goals asked for. There are few of them, so purely random
    /// draws can miss the target. Returns null if this draw can't meet it.
    /// </summary>
    private static Goal[]? DrawDuet(Goal[] candidates, Goal[] kept, int count, int duetGoals, SeededRandom random)
    {
        var duetCount = Math.Clamp(duetGoals - kept.Count(goal => goal.IsDuetOnly), 0, count);

        if (Draw([.. candidates.Where(goal => goal.IsDuetOnly)], kept, duetCount) is not { } duet
            || Draw([.. candidates.Where(goal => !goal.IsDuetOnly)], [.. kept, .. duet], count - duetCount) is not { } standard)
            return null;

        // Otherwise the duet goals would always come first.
        Goal[] drawn = [.. duet, .. standard];
        random.Shuffle(drawn);
        return drawn;
    }

    /// <summary>
    /// Takes the first goals, in order, that don't clash, backtracking from dead ends. Returns null only
    /// if no combination works.
    /// </summary>
    private static Goal[]? Draw(Goal[] candidates, Goal[] kept, int count)
    {
        var chosen = new List<Goal>(kept);
        return Fill(0) ? [.. chosen.Skip(kept.Length)] : null;

        bool Fill(int start)
        {
            if (chosen.Count == kept.Length + count)
                return true;

            for (var i = start; i < candidates.Length; i++)
            {
                if (chosen.Exists(other => Clash(candidates[i], other)))
                    continue;

                chosen.Add(candidates[i]);

                if (Fill(i + 1))
                    return true;

                chosen.RemoveAt(chosen.Count - 1);
            }

            return false;
        }
    }
}
