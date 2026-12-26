using Amazon.AuroraDsql.Npgsql;
using WingspanCompanion.Data;
using WingspanCompanion.Domain.Catalog;

// Usage: DSQL_ENDPOINT=... AWS_REGION=... CatalogSeed <catalog folder>
// Connects as admin with the caller's AWS credentials. Run CatalogCheck first; this doesn't validate.
if (args is not [var folder]
    || Environment.GetEnvironmentVariable("DSQL_ENDPOINT") is not { Length: > 0 } endpoint
    || Environment.GetEnvironmentVariable("AWS_REGION") is not { Length: > 0 } region)
{
    Console.Error.WriteLine("Usage: DSQL_ENDPOINT=... AWS_REGION=... CatalogSeed <catalog folder>");
    return 1;
}

var goals = Directory.GetFiles(folder, "*.json").SelectMany(file => CatalogJson.Parse(File.ReadAllText(file))).ToList();

await using var dsql = await AuroraDsql.CreateDataSourceAsync(new DsqlConfig { Host = endpoint, Region = region });
var version = await new CatalogWriter(dsql.DataSource).SeedAsync(goals);

Console.WriteLine($"Seeded catalog version {version}.");
return 0;
