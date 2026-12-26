using System.Diagnostics.CodeAnalysis;

namespace WingspanCompanion.Domain.Catalog;

/// <summary>
/// The lowercase form of single-word enum values, as used in the catalog, URLs and the database. Unlike
/// <see cref="Enum.TryParse{T}(string, out T)"/>, reading doesn't accept numbers.
/// </summary>
public static class EnumText
{
    public static string Write<T>(T value) where T : struct, Enum => value.ToString().ToLowerInvariant();

    public static bool TryRead<T>(string? text, [NotNullWhen(true)] out T? value) where T : struct, Enum
    {
        value = Enum.GetValues<T>().Where(candidate => Write(candidate) == text).Select(candidate => (T?)candidate).FirstOrDefault();
        return value is not null;
    }

    public static T Read<T>(string text) where T : struct, Enum =>
        TryRead<T>(text, out var value) ? value.Value : throw new FormatException($"'{text}' is not a {typeof(T).Name}.");
}
