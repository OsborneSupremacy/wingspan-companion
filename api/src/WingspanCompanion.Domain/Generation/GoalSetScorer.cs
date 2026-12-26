using WingspanCompanion.Domain.Catalog;

namespace WingspanCompanion.Domain.Generation;

/// <summary>Scores how well a set meets the soft rules in SPEC §5.2. Higher is better.</summary>
internal static class GoalSetScorer
{
    private const int MinTotalDifficulty = 9;
    private const int MaxTotalDifficulty = 14;
    private const int HardestDifficulty = 5;

    /// <summary>Unrated goals count as average, which keeps a fully unrated set inside the target range.</summary>
    private const int UnratedDifficulty = 3;

    private const int ExtraHardestPenalty = 3;
    private const int DuetGoalPenalty = 3;

    public static int DifficultyOf(Goal goal) => goal.Difficulty ?? UnratedDifficulty;

    public static int Score(IReadOnlyList<Goal> goals, GoalSetRequest request)
    {
        var total = goals.Sum(DifficultyOf);
        var outsideRange = Math.Max(0, Math.Max(MinTotalDifficulty - total, total - MaxTotalDifficulty));
        var extraHardest = Math.Max(0, goals.Count(goal => DifficultyOf(goal) == HardestDifficulty) - 1);

        var score = goals.Select(goal => goal.Source.Type).Distinct().Count()
                    - outsideRange
                    - (extraHardest * ExtraHardestPenalty);

        if (request.Mode == GameMode.Duet)
            score -= Math.Abs(goals.Count(goal => goal.IsDuetOnly) - request.DuetGoals) * DuetGoalPenalty;

        return score;
    }
}
