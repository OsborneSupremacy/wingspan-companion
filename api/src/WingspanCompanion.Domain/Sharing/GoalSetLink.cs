using System.Diagnostics.CodeAnalysis;
using System.Web;
using WingspanCompanion.Domain.Catalog;
using WingspanCompanion.Domain.Generation;

namespace WingspanCompanion.Domain.Sharing;

/// <summary>
/// A goal set as URL parameters (SPEC §5.3), such as
/// <c>r1=core-eggs-bowl&amp;r2=…&amp;r3=…&amp;r4=…&amp;side=green&amp;sets=core,european</c>.
/// Standard mode is the default, so <c>mode</c> is only written for duet games.
/// </summary>
public sealed record GoalSetLink
{
    /// <summary>Four goal IDs, in round order.</summary>
    public required IReadOnlyList<string> GoalIds { get; init; }

    public GameMode Mode { get; init; } = GameMode.Standard;

    public BoardSide? Side { get; init; }

    public IReadOnlyList<string> Sets { get; init; } = [];

    public IReadOnlyList<string> Modules { get; init; } = [];

    public string ToQueryString()
    {
        var parts = GoalIds.Select((id, index) => $"r{index + 1}={Uri.EscapeDataString(id)}").ToList();

        if (Mode == GameMode.Duet)
            parts.Add("mode=duet");

        if (Side is { } side)
            parts.Add($"side={side.ToString().ToLowerInvariant()}");

        AddList("sets", Sets);
        AddList("modules", Modules);

        return string.Join('&', parts);

        void AddList(string name, IReadOnlyList<string> values)
        {
            if (values.Count > 0)
                parts.Add($"{name}={string.Join(',', values.Select(Uri.EscapeDataString))}");
        }
    }

    /// <summary>
    /// Reads a query string, with or without the leading "?". Checks its form only: whether the goals
    /// exist is for the caller to check against the catalog.
    /// </summary>
    public static bool TryParse(string query, [NotNullWhen(true)] out GoalSetLink? link)
    {
        link = null;
        var values = HttpUtility.ParseQueryString(query);

        var goalIds = Enumerable.Range(1, GoalSetGenerator.Rounds).Select(round => values[$"r{round}"] ?? "").ToArray();
        if (goalIds.Any(string.IsNullOrWhiteSpace))
            return false;

        GameMode? mode = values["mode"] switch
        {
            null or "standard" => GameMode.Standard,
            "duet" => GameMode.Duet,
            _ => null
        };

        BoardSide? side = values["side"] switch
        {
            "green" => BoardSide.Green,
            "blue" => BoardSide.Blue,
            _ => null
        };

        // Standard games need a valid side; duet games mustn't have one.
        if (mode is null || (mode == GameMode.Standard ? side is null : values["side"] is not null))
            return false;

        var sets = SplitList(values["sets"]);
        var modules = SplitList(values["modules"]);
        if (!sets.All(Vocabulary.Sets.Contains) || !modules.All(Vocabulary.Modules.ContainsKey))
            return false;

        link = new GoalSetLink { GoalIds = goalIds, Mode = mode.Value, Side = side, Sets = sets, Modules = modules };
        return true;
    }

    private static string[] SplitList(string? value) =>
        (value ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
