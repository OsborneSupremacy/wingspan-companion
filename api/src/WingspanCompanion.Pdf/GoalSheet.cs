using QuestPDF;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WingspanCompanion.Domain.Catalog;
using WingspanCompanion.Domain.Sharing;

namespace WingspanCompanion.Pdf;

/// <summary>The printable page: four cards on the left and what they mean on the right (SPEC §8).</summary>
public sealed class GoalSheet : IDocument
{
    private const string Site = "https://wingspan.ahzborn.com/game?";

    private static readonly Dictionary<string, string> SetNames = new()
    {
        ["core"] = "Core", ["european"] = "European", ["oceania"] = "Oceania", ["asia"] = "Asia", ["americas"] = "Americas"
    };

    private static readonly Dictionary<string, string> SetMarks = new()
    {
        ["core"] = "core", ["european"] = "EE", ["oceania"] = "OE", ["asia"] = "A", ["americas"] = "AM"
    };

    private readonly IReadOnlyList<Goal> _goals;
    private readonly GoalSetLink _link;

    // The site is a personal project, which the free Community license covers.
    static GoalSheet() => Settings.License = LicenseType.Community;

    /// <param name="goals">Four goals, in round order.</param>
    /// <param name="link">The same goal set as a link, with the game's details.</param>
    public GoalSheet(IReadOnlyList<Goal> goals, GoalSetLink link) => (_goals, _link) = (goals, link);

    public DocumentMetadata GetMetadata() => new() { Title = "Wingspan end-of-round goals", Creator = "Wingspan Companion" };

    public void Compose(IDocumentContainer document) => document.Page(page =>
    {
        page.Size(PageSizes.Letter);
        page.Margin(0.5f, Unit.Inch);
        page.DefaultTextStyle(style => style.FontSize(10).FontColor(CardArt.Ink));

        page.Header().Element(ComposeHeader);
        page.Content().PaddingTop(14).Column(column =>
        {
            column.Spacing(28);

            foreach (var (index, goal) in _goals.Index())
                column.Item().ShowEntire().Row(row =>
                {
                    row.ConstantItem(CardSize.WithSurround).Element(cell => ComposeCard(cell, goal, index + 1));
                    row.ConstantItem(18);
                    row.RelativeItem().PaddingTop(CardSize.Surround).Element(cell => ComposeNotes(cell, goal, index + 1));
                });
        });
        page.Footer().Text("Print at 100% (actual size). Unofficial fan project, not affiliated with or endorsed by Stonemaier Games. "
                           + "Wingspan is a trademark of Stonemaier Games.")
            .FontSize(7).FontColor(CardArt.Muted);
    });

    private void ComposeHeader(IContainer container) => container.Column(column =>
    {
        var details = new List<string> { _link.Mode == GameMode.Duet ? "Duet game" : "Standard game" };

        if (_link.Side is { } side)
            details.Add($"{EnumText.Write(side)} side");

        if (_link.Sets.Count > 0)
            details.Add($"Sets: {string.Join(", ", _link.Sets.Select(set => SetNames[set]))}");

        if (_link.Modules.Count > 0)
            details.Add($"Modules: {string.Join(", ", _link.Modules)}");

        var url = Site + _link.ToQueryString();

        column.Spacing(3);
        column.Item().Text("End-of-round goals").FontSize(16).Bold();
        column.Item().Text(string.Join("  ·  ", details));
        column.Item().Hyperlink(url).Text(url).FontSize(7).FontColor(CardArt.Muted);
    });

    private static void ComposeNotes(IContainer container, Goal goal, int round) => container.Column(column =>
    {
        column.Spacing(4);
        column.Item().Text(text =>
        {
            text.Span($"Round {round}: ").FontSize(12).FontColor(CardArt.Muted);
            text.Span(goal.Title).FontSize(12).Bold();
        });

        if (goal.Notes is { } notes)
            column.Item().Text(notes);

        if (goal.Tiebreaker is { } tiebreaker)
            column.Item().Text(text =>
            {
                text.Span("Tiebreaker: ").Bold();
                text.Span(tiebreaker);
            });

        if (goal.FriendlyVariant is { } friendly)
            column.Item().Row(row =>
            {
                row.ConstantItem(8).PaddingTop(3).Height(7).Svg(CardArt.Star);
                row.ConstantItem(4);
                row.RelativeItem().Text(text =>
                {
                    text.Span("Friendly variant: ").Bold();
                    text.Span(friendly);
                });
            });

        if (goal.Source.Credit is { } credit)
            column.Item().Text(credit).FontSize(7).FontColor(CardArt.Muted);
    });

    private static void ComposeCard(IContainer container, Goal goal, int round) => container
        .Width(CardSize.WithSurround).Height(CardSize.WithSurround).Layers(layers =>
        {
            layers.Layer().Svg(CardArt.Background(goal));
            layers.Layer().AlignCenter().Text($"Round {round}").FontSize(6.5f).FontColor(CardArt.Muted);
            layers.PrimaryLayer().Padding(CardSize.Surround).Element(card => ComposeFace(card, goal));
        });

    private static void ComposeFace(IContainer container, Goal goal) => container.Layers(layers =>
    {
        var face = CardFace.For(goal);

        // Scaling is a safety net for long labels; the sizes below fit the catalog as it is.
        layers.PrimaryLayer().PaddingHorizontal(5).PaddingTop(4).PaddingBottom(11).AlignMiddle().ScaleToFit().Column(column =>
        {
            var rows = SplitRows(face.Above).Count() + SplitRows(face.Below).Count();
            var size = (rows, face.Label.Length) switch
            {
                (1, 0) => 40,
                (1, _) => 26,
                (2, _) => 21,
                _ => 14.5f
            };

            column.Spacing(2);
            AddIcons(face.Above);

            if (face.Label.Length > 0)
                column.Item().AlignCenter().Text(face.Label).AlignCenter().Bold().LineHeight(1.05f)
                    .FontSize(!face.IsNameStyle ? 7 : face.Label.Length > 24 ? 9 : 10.5f);

            AddIcons(face.Below);

            void AddIcons(IReadOnlyList<string> icons)
            {
                foreach (var iconRow in SplitRows(icons))
                    column.Item().AlignCenter().Row(row =>
                    {
                        // Three across have to share the card's width.
                        var side = Math.Min(size, iconRow.Length > 2 ? 19 : size);
                        row.Spacing(2);

                        foreach (var icon in iconRow)
                            row.ConstantItem(side).Height(side).Svg(CardArt.Icon(icon));
                    });
            }
        });

        layers.Layer().AlignBottom().PaddingBottom(3.5f).AlignCenter().Row(row =>
        {
            row.Spacing(1.5f);
            row.AutoItem().Text(Mark(goal)).FontSize(5).FontColor(CardArt.Muted);

            foreach (var side in goal.ScoringSides)
                row.ConstantItem(3.5f).PaddingTop(1.6f).Height(3.5f).Svg(CardArt.SideDot(side));
        });
    });

    /// <summary>Up to three icons share a row; four make two pairs.</summary>
    private static IEnumerable<string[]> SplitRows(IReadOnlyList<string> icons) => icons.Chunk(icons.Count == 4 ? 2 : 3);

    private static string Mark(Goal goal) => goal.Source.Type switch
    {
        SourceType.Official => SetMarks[goal.Source.Set!],
        SourceType.Fan => "fan",
        _ => "gen"
    };
}
