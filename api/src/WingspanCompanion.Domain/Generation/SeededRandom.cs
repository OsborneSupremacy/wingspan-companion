namespace WingspanCompanion.Domain.Generation;

/// <summary>
/// SplitMix64. Used instead of <see cref="Random"/> because .NET doesn't promise that a seed gives the
/// same sequence in every version, and a runtime upgrade must not change what a seed produces.
/// </summary>
internal sealed class SeededRandom(int seed)
{
    private ulong _state = unchecked((ulong)seed);

    /// <summary>Returns a number from 0 up to, but not including, <paramref name="max"/>.</summary>
    private int Next(int max)
    {
        unchecked
        {
            _state += 0x9E3779B97F4A7C15;
            var z = _state;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EB;
            z ^= z >> 31;
            return (int)(z % (ulong)max);
        }
    }

    public void Shuffle<T>(T[] items)
    {
        for (var i = items.Length - 1; i > 0; i--)
        {
            var j = Next(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }
}
