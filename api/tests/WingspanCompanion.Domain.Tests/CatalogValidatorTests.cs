using System.Text.Json.Nodes;

namespace WingspanCompanion.Domain.Tests;

public class CatalogValidatorTests
{
    private static readonly HashSet<string> Icons = ["egg"];

    private static readonly Goal Valid = TestGoals.Create("valid");

    private static readonly Goal ValidFan = TestGoals.Create("valid-fan", source: SourceType.Fan);

    private static readonly Goal ValidGenerated = TestGoals.Create("valid-generated", source: SourceType.Generated);

    public static TheoryData<string, Goal> BrokenGoals => new()
    {
        { "slug", Valid with { Id = "Not A Slug" } },
        { "cardLabel is 45", Valid with { CardLabel = new string('x', 45) } },
        { "blank", Valid with { CardLabel = "" } },
        { "unknown icon", Valid with { Icons = ["egg", "nope"] } },
        { "unknown category", Valid with { Category = "nope" } },
        { "unknown set", Valid with { RequiresSets = ["nope"] } },
        { "unknown module", Valid with { RequiresModules = ["nope"] } },
        { "needs 'americas'", Valid with { RequiresModules = ["hummingbirds"], RequiresSets = ["asia"] } },
        { "modes is empty", Valid with { Modes = [] } },
        { "at least one scoring side", Valid with { ScoringSides = [] } },
        { "duet-only", Valid with { Modes = [GameMode.Duet] } },
        { "can't be blue", Valid with { Notes = "Count birds; subtract 1 for each duck." } },
        { "can't be blue", Valid with { Notes = "−2 for every bird you've played." } },
        { "can't be blue", Valid with { Notes = "Score if you have more eggs than any other player." } },
        { "difficulty", Valid with { Difficulty = 6 } },
        { "birdShare", Valid with { BirdShare = 8 } },
        { "source.set", Valid with { Source = new GoalSource { Type = SourceType.Official } } },
        { "need notes", ValidFan with { Notes = " " } },
        { "need notes", ValidGenerated with { Notes = null } },
        { "source.credit", ValidFan with { Source = new GoalSource { Type = SourceType.Fan } } },
        { "need a measure", ValidGenerated with { Measure = null } }
    };

    [Theory]
    [MemberData(nameof(BrokenGoals))]
    public void Validate_BrokenGoal_ReportsOnlyThatError(string expected, Goal goal)
    {
        var issues = CatalogValidator.Validate([goal], [], Icons);

        var issue = issues.Should().ContainSingle().Subject;
        issue.Severity.Should().Be(IssueSeverity.Error);
        issue.Message.Should().Contain(expected);
    }

    public static TheoryData<Goal> GoodGoals =>
    [
        Valid, ValidFan, ValidGenerated,
        TestGoals.CreateDuet("duet", "duet-total"),
        Valid with { CardLabel = new string('x', 44) },
        Valid with { CardLabel = "", Icons = ["egg"] },
        Valid with { RequiresModules = ["hummingbirds"], RequiresSets = ["americas"] },
        Valid with { Notes = "Subtract 1 for each duck.", ScoringSides = [BoardSide.Green] },
        Valid with { Notes = "Count birds whose power gives something to other players." },
        Valid with { Notes = "Compare how far your marker has climbed." },
        Valid with { Notes = "Count birds worth 3-5 points." }
    ];

    [Theory]
    [MemberData(nameof(GoodGoals))]
    public void Validate_GoodGoal_ReportsNothing(Goal goal) =>
        CatalogValidator.Validate([goal], [], Icons).Should().BeEmpty();

    [Fact]
    public void Validate_UnapprovedGeneratedGoal_IsAnErrorOnlyInTheCatalog()
    {
        var draft = ValidGenerated with { Status = GoalStatus.Draft };

        CatalogValidator.Validate([], [draft], Icons).Should().BeEmpty();
        CatalogValidator.Validate([draft], [], Icons).Should().ContainSingle()
            .Which.Message.Should().Contain("approved");
    }

    [Fact]
    public void Validate_IdInCatalogAndDrafts_IsAnError() =>
        CatalogValidator.Validate([Valid], [Valid], Icons).Should().ContainSingle()
            .Which.Message.Should().Be("id is used 2 times");

    [Theory]
    [InlineData("Odd Duck", "Odd duck!", true)]
    [InlineData("Eggs in many baskets", "Eggs in many basket", true)]
    [InlineData("Birds worth 3 or less", "Birds worth 4 or less", false)]
    [InlineData("In row", "In now", false)]
    public void Validate_SimilarTitles_Warns(string first, string second, bool expectWarning)
    {
        var issues = CatalogValidator.Validate(
            [Valid with { Id = "a", Title = first }, Valid with { Id = "b", Title = second }], [], Icons);

        issues.Count.Should().Be(expectWarning ? 1 : 0);
        issues.Should().OnlyContain(issue => issue.Severity == IssueSeverity.Warning);
    }

    [Fact]
    public void Validate_SameMeasure_WarnsUnlessCustom()
    {
        CheckPair(MeasureKind.Count, 1).Should().ContainSingle().Which.Severity.Should().Be(IssueSeverity.Warning);
        CheckPair(MeasureKind.Count, 2).Should().BeEmpty();
        CheckPair(MeasureKind.Custom, 1).Should().BeEmpty();

        static IReadOnlyList<CatalogIssue> CheckPair(MeasureKind kind, int secondLimit) => CatalogValidator.Validate(
            [WithMeasure("first", kind, 1), WithMeasure("second", kind, secondLimit)], [], Icons);

        static Goal WithMeasure(string id, MeasureKind kind, int eggLimit) => TestGoals.Create(id) with
        {
            Measure = new Measure { Kind = kind, Subject = "bird", Filter = new JsonObject { ["eggLimit"] = eggLimit } }
        };
    }
}
