using QuestPDF.Fluent;
using UglyToad.PdfPig;
using WingspanCompanion.Domain.Sharing;

namespace WingspanCompanion.Pdf.Tests;

public class GoalSheetTests
{
    /// <summary>Drafts are included, so a goal that can't be printed is found before it's approved.</summary>
    private static readonly IReadOnlyList<Goal> AllGoals =
    [
        .. Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Goals"), "*.json", SearchOption.AllDirectories)
            .Order(StringComparer.Ordinal)
            .SelectMany(path => CatalogJson.Parse(File.ReadAllText(path)))
    ];

    private static Goal Find(string id) => AllGoals.Single(goal => goal.Id == id);

    private static PdfDocument Print(IReadOnlyList<Goal> goals, GoalSetLink? link = null)
    {
        link ??= new GoalSetLink { GoalIds = [.. goals.Select(goal => goal.Id)], Side = BoardSide.Green };
        return PdfDocument.Open(new GoalSheet(goals, link).GeneratePdf());
    }

    private static PdfDocument PrintSample() =>
        Print([Find("core-birds-forest"), Find("fan-odd-duck"), Find("core-egg-sets"), Find("ch-sitting-duck")]);

    private static string TextOf(PdfDocument pdf) =>
        string.Join(' ', pdf.GetPages().SelectMany(page => page.GetWords()).Select(word => word.Text));

    [Fact]
    public void Page_IsUsLetter()
    {
        using var pdf = PrintSample();

        var page = pdf.GetPages().Should().ContainSingle().Subject;
        page.Width.Should().BeApproximately(612, 0.01);
        page.Height.Should().BeApproximately(792, 0.01);
    }

    /// <summary>Measures the finished PDF, not the constants: scaling anywhere in the layout would show up.</summary>
    [Fact]
    public void CutMarks_AreExactlyOneInchApart()
    {
        using var pdf = PrintSample();

        var lines = pdf.GetPage(1).Paths
            .Where(path => path.IsStroked)
            .Select(path => path.GetBoundingRectangle())
            .Where(box => box is not null)
            .Select(box => box!.Value)
            .ToList();
        var vertical = lines.Where(box => box.Width < 1 && Math.Abs(box.Height - CardSize.MarkLength) < 0.6).ToList();
        var horizontal = lines.Where(box => box.Height < 1 && Math.Abs(box.Width - CardSize.MarkLength) < 0.6).ToList();

        // Four cards, each with two marks at both ends of every cut.
        vertical.Should().HaveCount(16);
        horizontal.Should().HaveCount(16);

        var cutsAcross = Positions(vertical.Select(box => (box.Left + box.Right) / 2));
        cutsAcross.Should().HaveCount(2);
        (cutsAcross[1] - cutsAcross[0]).Should().BeApproximately(72, 0.05);

        var cutsDown = Positions(horizontal.Select(box => (box.Top + box.Bottom) / 2));
        cutsDown.Should().HaveCount(8);
        foreach (var card in cutsDown.Chunk(2))
            (card[1] - card[0]).Should().BeApproximately(72, 0.05);

        static double[] Positions(IEnumerable<double> values) =>
            [.. values.Select(value => Math.Round(value, 2)).Distinct().Order()];
    }

    [Fact]
    public void Measurements_MatchTheSpec()
    {
        CardSize.Card.Should().Be(72);
        CardSize.Bleed.Should().BeApproximately(4.252f, 0.001f);
        CardSize.MarkGap.Should().BeApproximately(5.669f, 0.001f).And.BeGreaterThan(CardSize.Bleed);
    }

    [Fact]
    public void Notes_ShowEverythingAboutAGoal()
    {
        using var pdf = PrintSample();
        var goal = Find("fan-odd-duck");

        var text = TextOf(pdf);

        text.Should().Contain("Round 2: Odd Duck").And.Contain(goal.Notes).And.Contain("Tiebreaker: " + goal.Tiebreaker)
            .And.Contain("Friendly variant: " + goal.FriendlyVariant).And.Contain(goal.Source.Credit);
    }

    [Fact]
    public void Header_DescribesTheGame()
    {
        var goals = new[] { "asia-duet-total-on-map", "asia-duet-in-forest", "core-birds-forest", "ame-lane-bee" }.Select(Find).ToList();
        using var pdf = Print(goals, new GoalSetLink
        {
            GoalIds = [.. goals.Select(goal => goal.Id)], Mode = GameMode.Duet, Sets = ["asia", "americas"], Modules = ["hummingbirds"]
        });

        TextOf(pdf).Should().Contain("Duet game").And.Contain("Sets: Asia, Americas").And.Contain("Modules: hummingbirds")
            .And.Contain("Unofficial fan project").And.NotContain("side");
    }

    /// <summary>QuestPDF throws on characters missing from the font and on content that can't fit.</summary>
    [Fact]
    public void EveryGoal_PrintsAndFourFitOnAPage()
    {
        // The last page repeats a few goals if they don't divide by four.
        foreach (var goals in AllGoals.Chunk(4).Select(chunk => chunk.Length == 4 ? chunk : [.. AllGoals.TakeLast(4)]))
        {
            using var pdf = Print(goals);
            pdf.NumberOfPages.Should().Be(1, string.Join(", ", goals.Select(goal => goal.Id)));
        }
    }

    [Theory]
    [InlineData("core-bowl-birds-with-eggs", "nest-bowl,bird-card", "egg")]
    [InlineData("core-eggs-forest", "egg", "habitat-forest")]
    [InlineData("core-egg-sets", "egg-set", "habitat-wetland,habitat-grassland,habitat-forest")]
    [InlineData("asia-duet-rows-with-token", "row", "duet-token")]
    [InlineData("eur-worth-gt4", "bird-card,points-feather", "")]
    [InlineData("gen-mixed-neighborhood", "", "nest-bowl,nest-cavity,nest-ground,nest-platform")]
    [InlineData("fan-odd-duck", "", "")]
    public void CardFace_PutsTheLabelWhereItReadsNaturally(string id, string above, string below)
    {
        var face = CardFace.For(Find(id));

        string.Join(',', face.Above).Should().Be(above);
        string.Join(',', face.Below).Should().Be(below);
    }
}
