namespace WingspanCompanion.Domain.Catalog;

/// <summary>The known sets, modules and categories (SPEC §2).</summary>
public static class Vocabulary
{
    public static readonly IReadOnlySet<string> Sets =
        new HashSet<string> { "core", "european", "oceania", "asia", "americas" };

    /// <summary>Each module and the set it belongs to.</summary>
    public static readonly IReadOnlyDictionary<string, string> Modules =
        new Dictionary<string, string> { ["hummingbirds"] = "americas" };

    public static readonly IReadOnlySet<string> Categories = new HashSet<string>
    {
        "habitat", "eggs", "nests", "food", "cards", "powers", "tableau", "actions", "resources",
        "bird-attributes", "bird-art", "names-and-novelty", "expansion-mechanic",
        "duet-symbols", "duet-position", "duet-habitat", "duet-total", "special"
    };

    /// <summary>The similarity group of Oceania's "No goal" tile, which is only drawn on request.</summary>
    public const string NoGoalGroup = "no-goal";
}
