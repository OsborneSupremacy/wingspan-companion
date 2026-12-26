using System.Text.Json.Nodes;

namespace WingspanCompanion.Domain.Catalog;

public enum SourceType { Official, Fan, Generated }

public enum GameMode { Standard, Duet }

public enum BoardSide { Green, Blue }

public enum GoalStatus { Draft, Approved, Rejected }

public enum MeasureKind { Count, Most, Sum, Custom }

/// <summary>One end-of-round goal, as written in the catalog JSON (SPEC §3).</summary>
public sealed record Goal
{
    public required string Id { get; init; }

    public required string Title { get; init; }

    /// <summary>The text on the 1-inch card. May be empty when the icons say it all.</summary>
    public required string CardLabel { get; init; }

    public IReadOnlyList<string> Icons { get; init; } = [];

    public string? Notes { get; init; }

    public string? FriendlyVariant { get; init; }

    public string? Tiebreaker { get; init; }

    public required GoalSource Source { get; init; }

    public IReadOnlyList<string> RequiresSets { get; init; } = [];

    public IReadOnlyList<string> RequiresModules { get; init; } = [];

    public required IReadOnlyList<GameMode> Modes { get; init; }

    public required IReadOnlyList<BoardSide> ScoringSides { get; init; }

    public required string Category { get; init; }

    public required string SimilarityGroup { get; init; }

    /// <summary>1 (easy) to 5 (hard), or null until it has been rated.</summary>
    public int? Difficulty { get; init; }

    public double? BirdShare { get; init; }

    public Measure? Measure { get; init; }

    public required GoalStatus Status { get; init; }

    public bool NeedsReview { get; init; }

    public string? ReviewNotes { get; init; }

    public IReadOnlyList<string> Tags { get; init; } = [];

    /// <summary>True for goals that count duet tokens, which can't be used in a standard game.</summary>
    public bool IsDuetOnly => Modes is [GameMode.Duet];
}

public sealed record GoalSource
{
    public required SourceType Type { get; init; }

    public string? Set { get; init; }

    public string? Credit { get; init; }
}

public sealed record Measure
{
    public required MeasureKind Kind { get; init; }

    public string? Subject { get; init; }

    public string? Scope { get; init; }

    public JsonObject? Filter { get; init; }
}
