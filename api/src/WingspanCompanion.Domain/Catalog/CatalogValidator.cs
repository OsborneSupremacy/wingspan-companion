using System.Text.RegularExpressions;

namespace WingspanCompanion.Domain.Catalog;

public enum IssueSeverity { Error, Warning }

public sealed record CatalogIssue(IssueSeverity Severity, string GoalId, string Message);

/// <summary>Enforces the catalog rules in SPEC §3 and flags likely duplicates (§6.3).</summary>
public static partial class CatalogValidator
{
    public const int MaxCardLabelLength = 44;

    /// <param name="catalog">Goals from the catalog, which get seeded.</param>
    /// <param name="drafts">Goals still in review. They follow the same rules but needn't be approved.</param>
    /// <param name="iconKeys">Every key in the icon set.</param>
    public static IReadOnlyList<CatalogIssue> Validate(
        IReadOnlyList<Goal> catalog, IReadOnlyList<Goal> drafts, IReadOnlySet<string> iconKeys)
    {
        List<Goal> all = [.. catalog, .. drafts];

        return
        [
            .. all.SelectMany(goal => CheckGoal(goal, iconKeys).Select(message => Error(goal.Id, message))),
            .. catalog
                .Where(goal => goal.Source.Type == SourceType.Generated && goal.Status != GoalStatus.Approved)
                .Select(goal => Error(goal.Id, "generated goals must be approved before they join the catalog")),
            .. all.GroupBy(goal => goal.Id)
                .Where(group => group.Count() > 1)
                .Select(group => Error(group.Key, $"id is used {group.Count()} times")),
            .. FindPossibleDuplicates(all)
        ];
    }

    private static CatalogIssue Error(string id, string message) => new(IssueSeverity.Error, id, message);

    private static IEnumerable<string> CheckGoal(Goal goal, IReadOnlySet<string> iconKeys)
    {
        if (!Slug().IsMatch(goal.Id))
            yield return "id must be a lowercase slug, such as core-birds-forest";

        if (string.IsNullOrWhiteSpace(goal.Title))
            yield return "title is empty";

        if (string.IsNullOrWhiteSpace(goal.SimilarityGroup))
            yield return "similarityGroup is empty";

        if (goal.CardLabel.Length > MaxCardLabelLength)
            yield return $"cardLabel is {goal.CardLabel.Length} characters (the limit is {MaxCardLabelLength})";

        if (string.IsNullOrWhiteSpace(goal.CardLabel) && goal.Icons.Count == 0)
            yield return "the card would be blank: it has no cardLabel and no icons";

        foreach (var icon in goal.Icons.Where(icon => !iconKeys.Contains(icon)))
            yield return $"unknown icon '{icon}'";

        if (!Vocabulary.Categories.Contains(goal.Category))
            yield return $"unknown category '{goal.Category}'";

        foreach (var set in goal.RequiresSets.Where(set => !Vocabulary.Sets.Contains(set)))
            yield return $"unknown set '{set}' in requiresSets";

        foreach (var module in goal.RequiresModules)
        {
            if (!Vocabulary.Modules.TryGetValue(module, out var owningSet))
                yield return $"unknown module '{module}' in requiresModules";
            else if (!goal.RequiresSets.Contains(owningSet))
                yield return $"module '{module}' needs '{owningSet}' in requiresSets";
        }

        if (goal.Modes.Count == 0)
            yield return "modes is empty";

        if (goal.Modes.Contains(GameMode.Standard) && goal.ScoringSides.Count == 0)
            yield return "standard goals need at least one scoring side";

        if (goal.IsDuetOnly && goal.ScoringSides.Count > 0)
            yield return "duet-only goals can't have scoringSides";

        if (goal.ScoringSides.Contains(BoardSide.Blue) && NotBlueCompatible().IsMatch(goal.Notes ?? ""))
            yield return "goals that subtract points or compare players can't be blue";

        if (goal.Difficulty is < 1 or > 5)
            yield return "difficulty must be from 1 to 5";

        if (goal.BirdShare is < 0 or > 1)
            yield return "birdShare must be from 0 to 1";

        if (goal.Source.Type == SourceType.Official)
        {
            if (goal.Source.Set is null || !Vocabulary.Sets.Contains(goal.Source.Set))
                yield return "official goals need a known source.set";
        }
        else
        {
            if (string.IsNullOrWhiteSpace(goal.Notes))
                yield return "fan and generated goals need notes";

            if (string.IsNullOrWhiteSpace(goal.Source.Credit))
                yield return "fan and generated goals need a source.credit";
        }

        if (goal.Source.Type == SourceType.Generated && goal.Measure is null)
            yield return "generated goals need a measure";
    }

    private static IEnumerable<CatalogIssue> FindPossibleDuplicates(IReadOnlyList<Goal> goals)
    {
        for (var i = 0; i < goals.Count; i++)
        for (var j = i + 1; j < goals.Count; j++)
        {
            var (a, b) = (goals[i], goals[j]);

            // A repeated id is already an error.
            if (a.Id == b.Id)
                continue;

            if (HaveSimilarTitles(a.Title, b.Title))
                yield return new(IssueSeverity.Warning, b.Id, $"possible duplicate of {a.Id}: similar title");
            else if (HaveSameMeasure(a.Measure, b.Measure))
                yield return new(IssueSeverity.Warning, b.Id, $"possible duplicate of {a.Id}: same measure");
        }
    }

    private static bool HaveSimilarTitles(string a, string b)
    {
        var (left, right) = (Normalize(a), Normalize(b));

        // One edit is a likely typo in a long title, but a different word in a short one. Digits are
        // never typos: "worth 3 or less" and "worth 4 or less" are different goals.
        return left == right
               || (Math.Min(left.Length, right.Length) >= 8
                   && Digits(left) == Digits(right)
                   && EditDistance(left, right) <= 1);

        static string Normalize(string title) =>
            string.Concat(title.Where(char.IsLetterOrDigit)).ToLowerInvariant();

        static string Digits(string title) => string.Concat(title.Where(char.IsDigit));
    }

    /// <summary>Custom measures say little by themselves, so they are never compared.</summary>
    private static bool HaveSameMeasure(Measure? a, Measure? b) =>
        a is not null && b is not null
        && a.Kind != MeasureKind.Custom
        && a.Kind == b.Kind && a.Subject == b.Subject && a.Scope == b.Scope
        && System.Text.Json.Nodes.JsonNode.DeepEquals(a.Filter ?? [], b.Filter ?? []);

    private static int EditDistance(string a, string b)
    {
        var previous = Enumerable.Range(0, b.Length + 1).ToArray();

        for (var i = 1; i <= a.Length; i++)
        {
            var current = new int[b.Length + 1];
            current[0] = i;

            for (var j = 1; j <= b.Length; j++)
                current[j] = Math.Min(
                    Math.Min(previous[j], current[j - 1]) + 1,
                    previous[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));

            previous = current;
        }

        return previous[b.Length];
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex Slug();

    /// <summary>
    /// The catalog has no field for these properties, so this looks for the wording. It is narrow on
    /// purpose: "gives something to other players" and "compare how far your marker has climbed" are fine.
    /// </summary>
    [GeneratedRegex(
        @"\bsubtract|\bminus\b|\blose \d|(?<![\w\d])[−-]\d|\bthan (any |all |every |each |the |your )*(other players?|opponents?|neighbou?rs?)\b",
        RegexOptions.IgnoreCase)]
    private static partial Regex NotBlueCompatible();
}
