using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.TestUtilities;
using WingspanCompanion.Data;

namespace WingspanCompanion.Api.Tests;

public class FunctionTests
{
    private const string Generate = "GET /api/goal-sets/generate";

    private readonly FakeReader _reader = new();

    private readonly Function _function;

    public FunctionTests() => _function = new Function(() => Task.FromResult<ICatalogReader>(_reader));

    private async Task<(int Status, JsonNode Body, string CacheControl)> SendAsync(
        string route, string query = "", string? id = null)
    {
        var response = await _function.HandleAsync(new APIGatewayHttpApiV2ProxyRequest
        {
            RouteKey = route,
            // API Gateway leaves this out when there is no query string.
            QueryStringParameters = query == ""
                ? null
                : query.Split('&').Select(pair => pair.Split('=')).ToDictionary(pair => pair[0], pair => pair[1]),
            PathParameters = id is null ? null : new Dictionary<string, string> { ["id"] = id }
        }, new TestLambdaContext());

        return (response.StatusCode, JsonNode.Parse(response.Body)!, response.Headers["Cache-Control"]);
    }

    private static string[] Ids(JsonNode body) => [.. body["goals"]!.AsArray().Select(goal => (string)goal!["id"]!)];

    // --- GET /api/goals ---

    [Fact]
    public async Task ListGoals_NoFilters_ReturnsEverything()
    {
        var (status, body, cacheControl) = await SendAsync("GET /api/goals");

        status.Should().Be(200);
        Ids(body).Should().HaveCount(DatabaseFixture.RealCatalog.Count);
        cacheControl.Should().Contain("s-maxage");
    }

    public static TheoryData<string, Func<Goal, bool>> Filters => new()
    {
        { "mode=standard", goal => goal.Modes.Contains(GameMode.Standard) },
        { "side=blue", goal => goal.ScoringSides.Contains(BoardSide.Blue) },
        { "sets=core", goal => goal.RequiresSets.Count == 0 },
        { "sets=core,asia", goal => goal.RequiresSets.All(set => set == "asia") },
        { "modules=", goal => goal.RequiresModules.Count == 0 },
        { "source=fan", goal => goal.Source.Type == SourceType.Fan },
        { "category=eggs,food", goal => goal.Category is "eggs" or "food" },
        { "source=official&category=eggs", goal => goal is { Source.Type: SourceType.Official, Category: "eggs" } }
    };

    [Theory]
    [MemberData(nameof(Filters))]
    public async Task ListGoals_Filter_ReturnsMatchingGoals(string query, Func<Goal, bool> matches)
    {
        var (_, body, _) = await SendAsync("GET /api/goals", query);

        var expected = DatabaseFixture.RealCatalog.Where(matches).Select(goal => goal.Id).ToArray();
        expected.Should().NotBeEmpty().And.HaveCountLessThan(DatabaseFixture.RealCatalog.Count);
        Ids(body).Should().BeEquivalentTo(expected);
    }

    // --- GET /api/goals/{id} ---

    [Fact]
    public async Task GetGoal_Known_ReturnsDetails()
    {
        var (status, body, _) = await SendAsync("GET /api/goals/{id}", id: "fan-odd-duck");

        status.Should().Be(200);
        ((string)body["title"]!).Should().Be("Odd Duck");
        ((string)body["source"]!["type"]!).Should().Be("fan");
        body["scoringSides"]!.AsArray().Select(side => (string)side!).Should().Equal("green");
    }

    [Fact]
    public async Task GetGoal_Unknown_Returns404WithoutCaching()
    {
        var (status, _, cacheControl) = await SendAsync("GET /api/goals/{id}", id: "nope");

        status.Should().Be(404);
        cacheControl.Should().Be("no-store");
    }

    // --- GET /api/goal-sets/generate ---

    [Fact]
    public async Task Generate_WithSeed_IsRepeatableAndCacheable()
    {
        var first = await SendAsync(Generate, "side=green&seed=7");
        var second = await SendAsync(Generate, "side=green&seed=7");

        first.Status.Should().Be(200);
        Ids(first.Body).Should().HaveCount(4).And.Equal(Ids(second.Body));
        ((int)first.Body["seed"]!).Should().Be(7);
        first.CacheControl.Should().Contain("s-maxage");
    }

    [Fact]
    public async Task Generate_WithoutSeed_IsNotCached() =>
        (await SendAsync(Generate, "side=green")).CacheControl.Should().Be("no-store");

    [Fact]
    public async Task Generate_AllOptions_AreHonored()
    {
        var (status, body, _) = await SendAsync(Generate,
            "mode=duet&sets=asia,americas&modules=hummingbirds&sources=official&duetGoals=3&allowNoGoal=true"
            + "&arrangeByDifficulty=true&locked=2:fan-odd-duck&exclude=core-birds-forest&seed=1");

        status.Should().Be(200);
        var ids = Ids(body);
        ids[1].Should().Be("fan-odd-duck");
        ids.Count(id => DatabaseFixture.RealCatalog.Single(goal => goal.Id == id).IsDuetOnly).Should().Be(3);
    }

    // --- GET /api/goal-sets/pdf ---

    private const string PdfQuery = "r1=core-birds-forest&r2=fan-odd-duck&r3=ch-sitting-duck&r4=core-eggs-bowl&side=green&sets=core";

    private Task<APIGatewayHttpApiV2ProxyResponse> PrintAsync(string? query) => _function.HandleAsync(
        new APIGatewayHttpApiV2ProxyRequest { RouteKey = "GET /api/goal-sets/pdf", RawQueryString = query },
        new TestLambdaContext());

    [Fact]
    public async Task Pdf_ShareLinkQuery_ReturnsACacheablePdf()
    {
        var response = await PrintAsync(PdfQuery);

        response.StatusCode.Should().Be(200);
        response.IsBase64Encoded.Should().BeTrue();
        response.Headers["Content-Type"].Should().Be("application/pdf");
        response.Headers["Cache-Control"].Should().Contain("s-maxage");
        Encoding.ASCII.GetString(Convert.FromBase64String(response.Body), 0, 5).Should().Be("%PDF-");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("r1=core-birds-forest&side=green")]
    [InlineData("r1=nope&r2=fan-odd-duck&r3=ch-sitting-duck&r4=core-eggs-bowl&side=green")]
    public async Task Pdf_InvalidQuery_Returns400(string? query)
    {
        var response = await PrintAsync(query);

        response.StatusCode.Should().Be(400);
        response.Headers["Cache-Control"].Should().Be("no-store");
    }

    // --- GET /api/meta ---

    [Fact]
    public async Task GetMeta_ReturnsTheVocabularyAndVersion()
    {
        var (status, body, _) = await SendAsync("GET /api/meta");

        status.Should().Be(200);
        body["sets"]!.AsArray().Should().HaveCount(5);
        ((string)body["modules"]![0]!["set"]!).Should().Be("americas");
        ((string)body["catalogVersion"]!).Should().Be("v1");
    }

    // --- Errors ---

    [Theory]
    [InlineData("GET /api/goals", "side=red")]
    [InlineData("GET /api/goals", "side=1")]
    [InlineData("GET /api/goals", "sets=nope")]
    [InlineData("GET /api/goals", "category=nope")]
    [InlineData("GET /api/goals", "source=nope")]
    [InlineData(Generate, "seed=1")]
    [InlineData(Generate, "side=green&seed=-1")]
    [InlineData(Generate, "side=green&seed=99999999999")]
    [InlineData(Generate, "side=green&sets=nope")]
    [InlineData(Generate, "side=green&allowNoGoal=yes")]
    [InlineData(Generate, "side=green&locked=fan-odd-duck")]
    [InlineData(Generate, "side=green&locked=1:fan-odd-duck,1:core-birds-forest")]
    [InlineData(Generate, "side=green&locked=9:fan-odd-duck")]
    [InlineData(Generate, "side=green&sources=")]
    public async Task InvalidQuery_Returns400WithAMessage(string route, string query)
    {
        var (status, body, cacheControl) = await SendAsync(route, query);

        status.Should().Be(400);
        ((string)body["error"]!).Should().NotBeEmpty();
        cacheControl.Should().Be("no-store");
    }

    [Fact]
    public async Task UnknownRoute_Returns404() => (await SendAsync("$default")).Status.Should().Be(404);

    [Fact]
    public async Task DatabaseFailure_Returns500WithoutDetailsAndThenRecovers()
    {
        _reader.Failure = new InvalidOperationException("secret detail");
        var (status, body, cacheControl) = await SendAsync("GET /api/goals");

        status.Should().Be(500);
        body.ToJsonString().Should().NotContain("secret");
        cacheControl.Should().Be("no-store");

        _reader.Failure = null;
        (await SendAsync("GET /api/goals")).Status.Should().Be(200);
    }

    // --- Catalog cache ---

    [Fact]
    public async Task Catalog_IsReadAgainOnlyWhenTheVersionChanges()
    {
        await SendAsync("GET /api/meta");
        await SendAsync("GET /api/meta");
        _reader.Reads.Should().Be(1);

        _reader.Version = "v2";
        var (_, body, _) = await SendAsync("GET /api/meta");

        ((string)body["catalogVersion"]!).Should().Be("v2");
        _reader.Reads.Should().Be(2);
    }

    // --- Lambda serialization ---

    /// <summary>Runs a request through the serializer Lambda will use, which fails on unregistered types.</summary>
    [Fact]
    public async Task LambdaSerializer_HandlesTheEventAndResponse()
    {
        var attribute = typeof(Function).Assembly.GetCustomAttribute<LambdaSerializerAttribute>()!;
        var serializer = (ILambdaSerializer)Activator.CreateInstance(attribute.SerializerType)!;
        const string json = """
            {"version":"2.0","routeKey":"GET /api/goals/{id}","rawPath":"/api/goals/fan-odd-duck","rawQueryString":"",
            "headers":{"host":"x"},"requestContext":{"http":{"method":"GET","path":"/api/goals/fan-odd-duck"}},
            "pathParameters":{"id":"fan-odd-duck"},"isBase64Encoded":false}
            """;

        var request = serializer.Deserialize<APIGatewayHttpApiV2ProxyRequest>(new MemoryStream(Encoding.UTF8.GetBytes(json)));
        var response = await _function.HandleAsync(request, new TestLambdaContext());
        using var output = new MemoryStream();
        serializer.Serialize(response, output);

        var result = JsonNode.Parse(output.ToArray())!;
        ((int)result["statusCode"]!).Should().Be(200);
        ((string)result["headers"]!["Content-Type"]!).Should().Be("application/json");
        ((string)result["body"]!).Should().Contain("Odd Duck");
    }

    private sealed class FakeReader : ICatalogReader
    {
        public string Version { get; set; } = "v1";

        public int Reads { get; private set; }

        public Exception? Failure { get; set; }

        public Task<string> ReadVersionAsync() => Failure is null ? Task.FromResult(Version) : throw Failure;

        public Task<CatalogSnapshot> ReadAsync()
        {
            if (Failure is not null)
                throw Failure;

            Reads++;
            return Task.FromResult(new CatalogSnapshot(Version, DatabaseFixture.RealCatalog));
        }
    }
}
