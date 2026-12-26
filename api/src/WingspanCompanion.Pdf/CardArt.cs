using System.Globalization;
using System.Reflection;
using System.Text;
using WingspanCompanion.Domain.Catalog;

namespace WingspanCompanion.Pdf;

/// <summary>The drawn parts of a card, as SVG. Icons come from assets/icons.</summary>
internal static class CardArt
{
    public const string Ink = "#2d2a26";

    public const string Muted = "#6b655c";

    private const string StandardCorner = "#bdb5a8";
    private const string DuetCorner = "#d79a92";
    private const float CornerRadius = 12;

    private static readonly Assembly Assembly = typeof(CardArt).Assembly;

    private static readonly Dictionary<string, string> Icons = Assembly.GetManifestResourceNames().ToDictionary(name => name, Read);

    /// <summary>A four-pointed star, drawn because the font doesn't have one.</summary>
    public const string Star =
        $"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 10 10"><path d="{StarPath}" fill="{Ink}"/></svg>""";

    private const string StarPath = "M5 0 L6.3 3.7 L10 5 L6.3 6.3 L5 10 L3.7 6.3 L0 5 L3.7 3.7 Z";

    public static string Icon(string key) => Icons[key];

    /// <summary>
    /// The card's corners, running into the bleed, and the cut marks around it. The drawing is
    /// <see cref="CardSize.WithSurround"/> points square, one unit to the point.
    /// </summary>
    public static string Background(Goal goal)
    {
        const float near = CardSize.Surround;
        const float far = CardSize.Surround + CardSize.Card;
        var svg = new StringBuilder();

        Add($"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {CardSize.WithSurround} {CardSize.WithSurround}">""");
        Add($"""<clipPath id="bleed"><rect x="{near - CardSize.Bleed}" y="{near - CardSize.Bleed}" width="{CardSize.Card + (2 * CardSize.Bleed)}" height="{CardSize.Card + (2 * CardSize.Bleed)}"/></clipPath>""");
        Add($"""<g clip-path="url(#bleed)" fill="{(goal.IsDuetOnly ? DuetCorner : StandardCorner)}">""");

        foreach (var x in (float[])[near, far])
        foreach (var y in (float[])[near, far])
            Add($"""<circle cx="{x}" cy="{y}" r="{CornerRadius}"/>""");

        Add($"</g>");
        Add($"""<g stroke="#000000" stroke-width="0.5">""");

        foreach (var cut in (float[])[near, far])
        foreach (var start in (float[])[0, far + CardSize.MarkGap])
        {
            var end = start + CardSize.MarkLength;
            Add($"""<line x1="{cut}" y1="{start}" x2="{cut}" y2="{end}"/><line x1="{start}" y1="{cut}" x2="{end}" y2="{cut}"/>""");
        }

        Add($"</g>");

        if (goal.FriendlyVariant is not null)
            Add($"""<path transform="translate({far - 9} {near + 2.5}) scale(0.65)" d="{StarPath}" fill="{Ink}"/>""");

        return svg.Append("</svg>").ToString();

        // SVG needs a point as the decimal separator, whatever the machine's culture.
        void Add(FormattableString part) => svg.Append(part.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>A dot in the color of a goal board side.</summary>
    public static string SideDot(BoardSide side) =>
        $"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 10 10"><circle cx="5" cy="5" r="5" fill="{(side == BoardSide.Green ? "#2f6b3f" : "#2f6fae")}"/></svg>""";

    private static string Read(string name)
    {
        using var reader = new StreamReader(Assembly.GetManifestResourceStream(name)!);
        return reader.ReadToEnd();
    }
}
