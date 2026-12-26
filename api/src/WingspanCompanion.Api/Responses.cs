using System.Text.Json.Serialization;
using Amazon.Lambda.APIGatewayEvents;
using WingspanCompanion.Domain.Catalog;

namespace WingspanCompanion.Api;

internal sealed record GoalResponse(
    string Id,
    string Title,
    string CardLabel,
    IReadOnlyList<string> Icons,
    string? Notes,
    string? FriendlyVariant,
    string? Tiebreaker,
    SourceResponse Source,
    IReadOnlyList<string> RequiresSets,
    IReadOnlyList<string> RequiresModules,
    IReadOnlyList<string> Modes,
    IReadOnlyList<string> ScoringSides,
    string Category,
    int? Difficulty,
    double? BirdShare,
    bool NeedsReview)
{
    public static GoalResponse From(Goal goal) => new(
        goal.Id, goal.Title, goal.CardLabel, goal.Icons, goal.Notes, goal.FriendlyVariant, goal.Tiebreaker,
        new SourceResponse(EnumText.Write(goal.Source.Type), goal.Source.Set, goal.Source.Credit),
        goal.RequiresSets, goal.RequiresModules,
        [.. goal.Modes.Select(EnumText.Write)], [.. goal.ScoringSides.Select(EnumText.Write)],
        goal.Category, goal.Difficulty, goal.BirdShare, goal.NeedsReview);
}

internal sealed record SourceResponse(string Type, string? Set, string? Credit);

internal sealed record GoalListResponse(IReadOnlyList<GoalResponse> Goals);

/// <param name="Goals">Four goals, in round order.</param>
internal sealed record GoalSetResponse(IReadOnlyList<GoalResponse> Goals, int Seed);

internal sealed record MetaResponse(
    IReadOnlyList<string> Sets,
    IReadOnlyList<ModuleResponse> Modules,
    IReadOnlyList<string> Categories,
    string CatalogVersion);

internal sealed record ModuleResponse(string Id, string Set);

internal sealed record ErrorResponse(string Error);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(GoalResponse))]
[JsonSerializable(typeof(GoalListResponse))]
[JsonSerializable(typeof(GoalSetResponse))]
[JsonSerializable(typeof(MetaResponse))]
[JsonSerializable(typeof(ErrorResponse))]
internal sealed partial class ApiJsonContext : JsonSerializerContext;

/// <summary>The types that cross the Lambda boundary.</summary>
[JsonSerializable(typeof(APIGatewayHttpApiV2ProxyRequest))]
[JsonSerializable(typeof(APIGatewayHttpApiV2ProxyResponse))]
public sealed partial class LambdaJsonContext : JsonSerializerContext;
