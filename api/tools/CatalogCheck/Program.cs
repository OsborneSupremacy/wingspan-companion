using System.Text.Json;
using WingspanCompanion.Domain.Catalog;

// Usage: CatalogCheck [repo root]. Exits with 1 if there are errors; warnings don't fail the check.
var root = args.Length > 0 ? args[0] : FindRepoRoot();

if (root is null || !Directory.Exists(Path.Combine(root, "data", "goals", "catalog")))
{
    Console.Error.WriteLine("Can't find data/goals/catalog. Pass the repo root as the first argument.");
    return 1;
}

var unreadable = 0;
var catalog = Load("catalog");
var drafts = Load("drafts");
var icons = Directory.GetFiles(Path.Combine(root, "assets", "icons"), "*.svg")
    .Select(path => Path.GetFileNameWithoutExtension(path))
    .ToHashSet();

var issues = CatalogValidator.Validate(catalog, drafts, icons);

foreach (var issue in issues.OrderBy(issue => issue.Severity))
    Console.WriteLine($"{issue.Severity.ToString().ToLowerInvariant()}: {issue.GoalId}: {issue.Message}");

var errors = unreadable + issues.Count(issue => issue.Severity == IssueSeverity.Error);
var warnings = issues.Count(issue => issue.Severity == IssueSeverity.Warning);

Console.WriteLine($"Checked {catalog.Count} catalog goals and {drafts.Count} drafts: {errors} errors, {warnings} warnings.");
return errors == 0 ? 0 : 1;

List<Goal> Load(string folder)
{
    var goals = new List<Goal>();
    var path = Path.Combine(root, "data", "goals", folder);

    if (!Directory.Exists(path))
        return goals;

    foreach (var file in Directory.GetFiles(path, "*.json").Order(StringComparer.Ordinal))
    {
        try
        {
            goals.AddRange(CatalogJson.Parse(File.ReadAllText(file)));
        }
        catch (JsonException exception)
        {
            unreadable++;
            Console.WriteLine($"error: {Path.GetRelativePath(root, file)}: {exception.Message}");
        }
    }

    return goals;
}

static string? FindRepoRoot()
{
    var directory = new DirectoryInfo(Directory.GetCurrentDirectory());

    while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "data", "goals", "catalog")))
        directory = directory.Parent;

    return directory?.FullName;
}
