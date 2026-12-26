using System.Text.RegularExpressions;
using WingspanCompanion.Domain.Catalog;

namespace WingspanCompanion.Pdf;

/// <summary>What goes where on a card (SPEC §8.2): icons, then the label, then any remaining icons.</summary>
internal sealed partial record CardFace(IReadOnlyList<string> Above, string Label, IReadOnlyList<string> Below)
{
    public bool IsNameStyle => Above.Count == 0 && Below.Count == 0;

    public static CardFace For(Goal goal)
    {
        // "Sets of" introduces its icons.
        if (goal.CardLabel.EndsWith(" of", StringComparison.OrdinalIgnoreCase))
            return new CardFace([], goal.CardLabel, goal.Icons);

        if (goal.Icons.Count < 2 || !LeadsIntoIcon().IsMatch(goal.CardLabel))
            return new CardFace(goal.Icons, goal.CardLabel, []);

        // "bowl nest, bird WITH egg": the bird, if there is one, ends the first half.
        var bird = goal.Icons.Index().FirstOrDefault(icon => icon.Item == "bird-card").Index;
        return new CardFace([.. goal.Icons.Take(bird + 1)], goal.CardLabel, [.. goal.Icons.Skip(bird + 1)]);
    }

    /// <summary>A label such as "In", "With no" or "…at least one of your", which an icon has to finish.</summary>
    [GeneratedRegex(@"\b(in|on|with|with no|your)$", RegexOptions.IgnoreCase)]
    private static partial Regex LeadsIntoIcon();
}
