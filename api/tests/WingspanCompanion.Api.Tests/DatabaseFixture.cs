using Npgsql;
using Testcontainers.PostgreSql;
using YamlDotNet.Serialization;

namespace WingspanCompanion.Api.Tests;

/// <summary>
/// Postgres standing in for Aurora DSQL, which has no local emulator. It runs the real migrations, but
/// it accepts things DSQL would reject, so passing here doesn't prove the schema works on DSQL.
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public static IReadOnlyList<Goal> RealCatalog { get; } =
    [
        .. Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Catalog"), "*.json")
            .SelectMany(path => CatalogJson.Parse(File.ReadAllText(path)))
    ];

    /// <summary>Connects as the owner, as the seeder does.</summary>
    public NpgsqlDataSource Admin { get; private set; } = null!;

    /// <summary>Connects as the API's role, so a missing grant fails the tests.</summary>
    public NpgsqlDataSource Api { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        Admin = NpgsqlDataSource.Create(_container.GetConnectionString());

        foreach (var sql in ReadMigrations())
        {
            await using var command = Admin.CreateCommand(sql);
            await command.ExecuteNonQueryAsync();
        }

        Api = NpgsqlDataSource.Create(
            new NpgsqlConnectionStringBuilder(_container.GetConnectionString()) { Options = "-c role=wingspan_api" });
    }

    public async Task DisposeAsync()
    {
        await Api.DisposeAsync();
        await Admin.DisposeAsync();
        await _container.DisposeAsync();
    }

    private static IEnumerable<string> ReadMigrations()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "Db");
        var changelog = new DeserializerBuilder().Build()
            .Deserialize<Dictionary<string, List<Dictionary<string, Dictionary<string, object>>>>>(
                File.ReadAllText(Path.Combine(folder, "changelog.yaml")));

        return changelog["databaseChangeLog"]
            .SelectMany(entry => (List<object>)entry["changeSet"]["changes"])
            .Select(change => (Dictionary<object, object>)((Dictionary<object, object>)change)["sqlFile"])
            .Select(sqlFile => File.ReadAllText(Path.Combine(folder, (string)sqlFile["path"])))
            // DSQL's own syntax, which Postgres doesn't know.
            .Where(sql => !sql.Contains("AWS IAM GRANT"));
    }
}
