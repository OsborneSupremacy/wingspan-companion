using WingspanCompanion.Domain.Catalog;

namespace WingspanCompanion.Domain.Generation;

/// <summary>What to generate (SPEC §5.1).</summary>
public sealed record GoalSetRequest
{
    public GameMode Mode { get; init; } = GameMode.Standard;

    /// <summary>Required in standard mode; must be null in duet mode, which has no board sides.</summary>
    public BoardSide? Side { get; init; }

    public IReadOnlyCollection<string> Sets { get; init; } = [];

    public IReadOnlyCollection<string> Modules { get; init; } = [];

    public IReadOnlyCollection<SourceType> Sources { get; init; } =
        [SourceType.Official, SourceType.Fan, SourceType.Generated];

    public bool AllowNoGoal { get; init; }

    /// <summary>Goal IDs to keep, by round (1–4).</summary>
    public IReadOnlyDictionary<int, string> Locked { get; init; } = new Dictionary<int, string>();

    /// <summary>Goal IDs to leave out, newest first. If too few goals remain, the oldest are let back in.</summary>
    public IReadOnlyList<string> Exclude { get; init; } = [];

    /// <summary>The number of duet-token goals to aim for in duet mode.</summary>
    public int DuetGoals { get; init; } = 2;

    /// <summary>Puts harder goals in later rounds. Locked goals don't move.</summary>
    public bool ArrangeByDifficulty { get; init; }

    /// <summary>Null picks a random seed, which is returned with the result.</summary>
    public int? Seed { get; init; }
}

/// <param name="Goals">Four goals, in round order.</param>
/// <param name="Seed">The seed used. The same request, seed and catalog give the same goals.</param>
public sealed record GoalSet(IReadOnlyList<Goal> Goals, int Seed);

/// <summary>The request is invalid, or no goal set can satisfy it. The message is safe to show.</summary>
public sealed class GoalGenerationException(string message) : Exception(message);
