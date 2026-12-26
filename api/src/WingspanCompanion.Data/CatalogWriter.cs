using Amazon.AuroraDsql.Npgsql;
using Npgsql;
using NpgsqlTypes;
using WingspanCompanion.Domain.Catalog;

namespace WingspanCompanion.Data;

/// <summary>Makes the database match the catalog (SPEC §6). Safe to run again at any time.</summary>
public sealed class CatalogWriter(NpgsqlDataSource dataSource)
{
    private const int MaxRetries = 3;

    /// <summary>
    /// Writes the approved goals and removes any others. Each goal gets its own transaction, because DSQL
    /// limits a transaction to 3,000 changed rows. The version is written last, so the API doesn't pick
    /// up the new catalog until all of it is there.
    /// </summary>
    /// <returns>The new catalog version.</returns>
    public async Task<string> SeedAsync(IReadOnlyList<Goal> catalog)
    {
        var goals = catalog.Where(goal => goal.Status == GoalStatus.Approved).ToList();

        // Far more likely to be a wrong path than a wish to empty the site.
        if (goals.Count == 0)
            throw new InvalidOperationException("There are no approved goals to seed.");

        foreach (var goal in goals)
            await RunAsync(connection => WriteGoalAsync(connection, goal));

        var ids = goals.Select(goal => goal.Id).ToArray();
        var version = CatalogVersion.Compute(goals);

        await RunAsync(async connection =>
        {
            await using var batch = new NpgsqlBatch(connection);
            // Wrapped, because "params" would otherwise spread the array into separate values.
            Add(batch, "DELETE FROM goal WHERE goal_id <> ALL ($1)", new NpgsqlParameter { Value = ids });
            Add(batch,
                """
                INSERT INTO catalog_version (id, version, seeded_at) VALUES (1, $1, now())
                ON CONFLICT (id) DO UPDATE SET version = excluded.version, seeded_at = excluded.seeded_at
                """,
                version);
            await batch.ExecuteNonQueryAsync();
        });

        return version;
    }

    private Task RunAsync(Func<NpgsqlConnection, Task> work) =>
        OccRetry.WithTransactionRetryAsync(dataSource, MaxRetries, work, null, CancellationToken.None);

    private static async Task WriteGoalAsync(NpgsqlConnection connection, Goal goal)
    {
        await using var batch = new NpgsqlBatch(connection);

        Add(batch,
            """
            INSERT INTO goal (goal_id, title, card_label, notes, friendly_variant, tiebreaker, source_type,
                              source_set, source_credit, category, similarity_group, difficulty, bird_share,
                              needs_review)
            VALUES ($1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14)
            ON CONFLICT (goal_id) DO UPDATE SET
                title = excluded.title, card_label = excluded.card_label, notes = excluded.notes,
                friendly_variant = excluded.friendly_variant, tiebreaker = excluded.tiebreaker,
                source_type = excluded.source_type, source_set = excluded.source_set,
                source_credit = excluded.source_credit, category = excluded.category,
                similarity_group = excluded.similarity_group, difficulty = excluded.difficulty,
                bird_share = excluded.bird_share, needs_review = excluded.needs_review
            """,
            goal.Id, goal.Title, goal.CardLabel, Text(goal.Notes), Text(goal.FriendlyVariant), Text(goal.Tiebreaker),
            EnumText.Write(goal.Source.Type), Text(goal.Source.Set), Text(goal.Source.Credit),
            goal.Category, goal.SimilarityGroup,
            new NpgsqlParameter { Value = (object?)goal.Difficulty ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Smallint },
            new NpgsqlParameter { Value = (object?)goal.BirdShare ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Double },
            goal.NeedsReview);

        AddList("goal_icon", "icon_key", goal.Icons);
        AddList("goal_required_set", "set_key", goal.RequiresSets);
        AddList("goal_required_module", "module_key", goal.RequiresModules);
        AddList("goal_mode", "mode", goal.Modes.Select(EnumText.Write));
        AddList("goal_scoring_side", "side", goal.ScoringSides.Select(EnumText.Write));

        await batch.ExecuteNonQueryAsync();

        // The table and column names are the constants above, never input.
        void AddList(string table, string column, IEnumerable<string> values)
        {
            Add(batch, $"DELETE FROM {table} WHERE goal_id = $1", goal.Id);

            foreach (var (position, value) in values.Index())
                Add(batch, $"INSERT INTO {table} (goal_id, position, {column}) VALUES ($1, $2, $3)",
                    goal.Id, (short)position, value);
        }
    }

    /// <summary>A nullable string needs its type spelled out, or Npgsql can't type the null.</summary>
    private static NpgsqlParameter Text(string? value) =>
        new() { Value = (object?)value ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Varchar };

    private static void Add(NpgsqlBatch batch, string sql, params object[] values)
    {
        var command = new NpgsqlBatchCommand(sql);

        foreach (var value in values)
            command.Parameters.Add(value as NpgsqlParameter ?? new NpgsqlParameter { Value = value });

        batch.BatchCommands.Add(command);
    }
}
