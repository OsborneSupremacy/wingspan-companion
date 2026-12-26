namespace WingspanCompanion.Pdf;

/// <summary>The measurements in SPEC §8.1, in points (72 to an inch).</summary>
public static class CardSize
{
    private const float PointsPerMillimeter = 72 / 25.4f;

    /// <summary>The finished card: 1 inch, like the official tiles.</summary>
    public const float Card = 72;

    public const float Bleed = 1.5f * PointsPerMillimeter;

    /// <summary>The space between the card and its cut marks. Wider than the bleed, so they don't touch.</summary>
    public const float MarkGap = 2 * PointsPerMillimeter;

    public const float MarkLength = 3 * PointsPerMillimeter;

    /// <summary>The space around the card that holds the bleed and cut marks.</summary>
    public const float Surround = MarkGap + MarkLength;

    public const float WithSurround = Card + (2 * Surround);
}
