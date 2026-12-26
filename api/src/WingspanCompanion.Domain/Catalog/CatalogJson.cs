using System.Text.Json;
using System.Text.Json.Serialization;

namespace WingspanCompanion.Domain.Catalog;

/// <summary>
/// Reads goal files. Reading is strict: unknown properties, unknown enum values and unexpected nulls
/// throw a <see cref="JsonException"/>, so a typo in the catalog can't pass unnoticed.
/// </summary>
public static class CatalogJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = false,
        NumberHandling = JsonNumberHandling.Strict,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) }
    };

    public static IReadOnlyList<Goal> Parse(string json) =>
        JsonSerializer.Deserialize<GoalFile>(json, Options)?.Goals
        ?? throw new JsonException("The file is empty.");

    private sealed record GoalFile
    {
        public required IReadOnlyList<Goal> Goals { get; init; }
    }
}
