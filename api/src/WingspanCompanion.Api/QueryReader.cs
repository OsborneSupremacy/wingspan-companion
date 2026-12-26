using System.Globalization;
using WingspanCompanion.Domain.Catalog;
using WingspanCompanion.Domain.Generation;

namespace WingspanCompanion.Api;

/// <summary>The request can't be answered as asked. The message is safe to show.</summary>
internal sealed class BadRequestException(string message) : Exception(message);

/// <summary>Reads typed values from the query string. Unknown values are errors, never ignored.</summary>
internal sealed class QueryReader(IDictionary<string, string>? query)
{
    public string? Text(string name) => query is not null && query.TryGetValue(name, out var value) ? value : null;

    public T? Enum<T>(string name) where T : struct, Enum =>
        Text(name) is not { } text ? null
        : EnumText.TryRead<T>(text, out var value) ? value
        : throw Invalid(name, text);

    /// <summary>A comma-separated list, or null if the parameter is missing.</summary>
    public IReadOnlyList<string>? List(string name) =>
        Text(name)?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>A list whose values must all be known.</summary>
    public IReadOnlyList<string>? List(string name, IEnumerable<string> known)
    {
        var values = List(name);
        return values?.FirstOrDefault(value => !known.Contains(value)) is { } unknown ? throw Invalid(name, unknown) : values;
    }

    public IReadOnlyList<T>? EnumList<T>(string name) where T : struct, Enum =>
        List(name)?.Select(text => EnumText.TryRead<T>(text, out var value) ? value.Value : throw Invalid(name, text)).ToList();

    public int? Int(string name) =>
        Text(name) is not { } text ? null
        : int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value
        : throw Invalid(name, text);

    public bool Bool(string name) => Text(name) switch
    {
        null or "false" => false,
        "true" => true,
        var text => throw Invalid(name, text)
    };

    public GoalSetRequest GoalSetRequest()
    {
        var defaults = new GoalSetRequest();
        return new GoalSetRequest
        {
            Mode = Enum<GameMode>("mode") ?? defaults.Mode,
            Side = Enum<BoardSide>("side"),
            Sets = List("sets") ?? [],
            Modules = List("modules") ?? [],
            Sources = EnumList<SourceType>("sources") ?? defaults.Sources,
            AllowNoGoal = Bool("allowNoGoal"),
            Locked = Locked(),
            Exclude = List("exclude") ?? [],
            DuetGoals = Int("duetGoals") ?? defaults.DuetGoals,
            ArrangeByDifficulty = Bool("arrangeByDifficulty"),
            Seed = Int("seed")
        };
    }

    /// <summary>Reads <c>locked=1:core-eggs-bowl,3:fan-odd-duck</c>.</summary>
    private Dictionary<int, string> Locked()
    {
        var locked = new Dictionary<int, string>();

        foreach (var entry in List("locked") ?? [])
            if (entry.Split(':') is not [var round, { Length: > 0 } id]
                || !int.TryParse(round, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
                || !locked.TryAdd(number, id))
                throw Invalid("locked", entry);

        return locked;
    }

    private static BadRequestException Invalid(string name, string value) => new($"'{value}' isn't valid for '{name}'.");
}
