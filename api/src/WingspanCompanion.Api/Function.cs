using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Amazon.AuroraDsql.Npgsql;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.Serialization.SystemTextJson;
using QuestPDF.Fluent;
using WingspanCompanion.Api;
using WingspanCompanion.Data;
using WingspanCompanion.Domain.Catalog;
using WingspanCompanion.Domain.Generation;
using WingspanCompanion.Domain.Sharing;
using WingspanCompanion.Pdf;

[assembly: LambdaSerializer(typeof(SourceGeneratorLambdaJsonSerializer<LambdaJsonContext>))]

namespace WingspanCompanion.Api;

/// <summary>The Lambda behind every API route (SPEC §7.2). API Gateway sends payload format 2.0.</summary>
public sealed class Function
{
    /// <summary>
    /// Browsers keep a response for 5 minutes and CloudFront for a day. Deploys invalidate CloudFront.
    /// </summary>
    private const string Cacheable = "public, max-age=300, s-maxage=86400";

    private const string NotCacheable = "no-store";

    private readonly Func<Task<ICatalogReader>> _createReader;

    private CatalogCache? _cache;

    public Function() : this(ConnectAsync)
    {
    }

    internal Function(Func<Task<ICatalogReader>> createReader) => _createReader = createReader;

    public async Task<APIGatewayHttpApiV2ProxyResponse> HandleAsync(
        APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        try
        {
            var query = new QueryReader(request.QueryStringParameters);

            return request.RouteKey switch
            {
                "GET /api/goals" => ListGoals(await GetCatalogAsync(), query),
                "GET /api/goals/{id}" => GetGoal(await GetCatalogAsync(), request.PathParameters["id"]),
                "GET /api/goal-sets/generate" => GenerateGoalSet(await GetCatalogAsync(), query),
                "GET /api/goal-sets/pdf" => PrintGoalSet(await GetCatalogAsync(), request.RawQueryString),
                "GET /api/meta" => GetMeta(await GetCatalogAsync()),
                _ => Error(HttpStatusCode.NotFound, "Not found.")
            };
        }
        catch (Exception exception) when (exception is BadRequestException or GoalGenerationException)
        {
            return Error(HttpStatusCode.BadRequest, exception.Message);
        }
        catch (Exception exception)
        {
            context.Logger.LogError(exception, "{RouteKey} failed", request.RouteKey);
            return Error(HttpStatusCode.InternalServerError, "Something went wrong.");
        }
    }

    private static async Task<ICatalogReader> ConnectAsync()
    {
        var dsql = await AuroraDsql.CreateDataSourceAsync(new DsqlConfig
        {
            Host = Variable("DSQL_ENDPOINT"),
            Region = Variable("AWS_REGION"),
            User = "wingspan_api"
        });
        return new CatalogReader(dsql.DataSource);

        static string Variable(string name) =>
            Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException($"{name} isn't set.");
    }

    private async Task<CatalogSnapshot> GetCatalogAsync()
    {
        _cache ??= new CatalogCache(await _createReader());
        return await _cache.GetAsync();
    }

    private static APIGatewayHttpApiV2ProxyResponse ListGoals(CatalogSnapshot catalog, QueryReader query)
    {
        var mode = query.Enum<GameMode>("mode");
        var side = query.Enum<BoardSide>("side");
        var sets = query.List("sets", Vocabulary.Sets);
        var modules = query.List("modules", Vocabulary.Modules.Keys);
        var sources = query.EnumList<SourceType>("source");
        var categories = query.List("category", Vocabulary.Categories);

        var goals = catalog.Goals.Where(goal =>
            (mode is null || goal.Modes.Contains(mode.Value))
            && (side is null || goal.ScoringSides.Contains(side.Value))
            && (sets is null || goal.RequiresSets.All(sets.Contains))
            && (modules is null || goal.RequiresModules.All(modules.Contains))
            && (sources is null || sources.Contains(goal.Source.Type))
            && (categories is null || categories.Contains(goal.Category)));

        return Json(new GoalListResponse([.. goals.Select(GoalResponse.From)]), ApiJsonContext.Default.GoalListResponse);
    }

    private static APIGatewayHttpApiV2ProxyResponse GetGoal(CatalogSnapshot catalog, string id) =>
        catalog.Goals.FirstOrDefault(goal => goal.Id == id) is { } goal
            ? Json(GoalResponse.From(goal), ApiJsonContext.Default.GoalResponse)
            : Error(HttpStatusCode.NotFound, "There's no goal with that id.");

    private static APIGatewayHttpApiV2ProxyResponse GenerateGoalSet(CatalogSnapshot catalog, QueryReader query)
    {
        var request = query.GoalSetRequest();
        var set = new GoalSetGenerator(catalog.Goals).Generate(request);

        // Without a seed, every request should give a new set.
        return Json(
            new GoalSetResponse([.. set.Goals.Select(GoalResponse.From)], set.Seed),
            ApiJsonContext.Default.GoalSetResponse,
            request.Seed is null ? NotCacheable : Cacheable);
    }

    /// <summary>
    /// Takes the same query string as a share link, and prints whatever goals it names: whether they make
    /// a balanced set was decided when it was generated.
    /// </summary>
    private static APIGatewayHttpApiV2ProxyResponse PrintGoalSet(CatalogSnapshot catalog, string? query)
    {
        if (!GoalSetLink.TryParse(query ?? "", out var link))
            throw new BadRequestException("The link needs r1 to r4, a side for standard games, and known sets and modules.");

        var goals = link.GoalIds
            .Select(id => catalog.Goals.FirstOrDefault(goal => goal.Id == id)
                          ?? throw new BadRequestException($"There's no goal with the id '{id}'."))
            .ToList();

        return new APIGatewayHttpApiV2ProxyResponse
        {
            StatusCode = (int)HttpStatusCode.OK,
            Body = Convert.ToBase64String(new GoalSheet(goals, link).GeneratePdf()),
            IsBase64Encoded = true,
            Headers = new Dictionary<string, string>
            {
                ["Content-Type"] = "application/pdf",
                ["Content-Disposition"] = "inline; filename=\"wingspan-goals.pdf\"",
                ["Cache-Control"] = Cacheable
            }
        };
    }

    private static APIGatewayHttpApiV2ProxyResponse GetMeta(CatalogSnapshot catalog) => Json(
        new MetaResponse(
            [.. Vocabulary.Sets],
            [.. Vocabulary.Modules.Select(module => new ModuleResponse(module.Key, module.Value))],
            [.. Vocabulary.Categories],
            catalog.Version),
        ApiJsonContext.Default.MetaResponse);

    private static APIGatewayHttpApiV2ProxyResponse Error(HttpStatusCode status, string message) =>
        Json(new ErrorResponse(message), ApiJsonContext.Default.ErrorResponse, NotCacheable, status);

    private static APIGatewayHttpApiV2ProxyResponse Json<T>(
        T body, JsonTypeInfo<T> type, string cacheControl = Cacheable, HttpStatusCode status = HttpStatusCode.OK) => new()
    {
        StatusCode = (int)status,
        Body = JsonSerializer.Serialize(body, type),
        Headers = new Dictionary<string, string>
        {
            ["Content-Type"] = "application/json",
            ["Cache-Control"] = cacheControl
        }
    };
}
