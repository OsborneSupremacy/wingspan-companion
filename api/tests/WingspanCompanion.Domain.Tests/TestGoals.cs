namespace WingspanCompanion.Domain.Tests;

internal static class TestGoals
{
    /// <summary>A valid goal that works everywhere. Its similarity group is its own id.</summary>
    public static Goal Create(string id, string category = "eggs", SourceType source = SourceType.Official) => new()
    {
        Id = id,
        Title = $"Title of {id}",
        CardLabel = id,
        Notes = "Count something.",
        Source = new GoalSource
        {
            Type = source,
            Set = source == SourceType.Official ? "core" : null,
            Credit = source == SourceType.Official ? null : "Someone"
        },
        Modes = [GameMode.Standard, GameMode.Duet],
        ScoringSides = [BoardSide.Green, BoardSide.Blue],
        Category = category,
        SimilarityGroup = id,
        Measure = source == SourceType.Generated ? new Measure { Kind = MeasureKind.Custom } : null,
        Status = GoalStatus.Approved
    };

    public static Goal CreateDuet(string id, string category) => Create(id, category) with
    {
        Modes = [GameMode.Duet],
        ScoringSides = [],
        RequiresSets = ["asia"]
    };

    /// <summary>One plain goal in each of four categories: a-eggs, b-food, c-nests, d-cards.</summary>
    public static Goal[] FourCategories() =>
        [Create("a-eggs"), Create("b-food", "food"), Create("c-nests", "nests"), Create("d-cards", "cards")];

    public static IReadOnlyList<Goal> RealCatalog() =>
    [
        .. Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Catalog"), "*.json")
            .SelectMany(path => CatalogJson.Parse(File.ReadAllText(path)))
    ];
}
