using System.Data;
using Npgsql;
using WingspanCompanion.Domain.Catalog;

namespace WingspanCompanion.Data;

public sealed record CatalogSnapshot(string Version, IReadOnlyList<Goal> Goals);

public interface ICatalogReader
{
    Task<string> ReadVersionAsync();

    Task<CatalogSnapshot> ReadAsync();
}

public sealed class CatalogReader(NpgsqlDataSource dataSource) : ICatalogReader
{
    private const string VersionSql = "SELECT version FROM catalog_version WHERE id = 1";

    public async Task<string> ReadVersionAsync()
    {
        await using var command = dataSource.CreateCommand(VersionSql);
        return await command.ExecuteScalarAsync() as string ?? throw NotSeeded();
    }

    /// <summary>Reads everything in one snapshot, so the goals always belong to the version returned.</summary>
    public async Task<CatalogSnapshot> ReadAsync()
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        // The only level DSQL supports.
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead);

        await using var batch = new NpgsqlBatch(connection, transaction);
        foreach (var sql in (string[])
                 [
                     VersionSql,
                     "SELECT goal_id, icon_key FROM goal_icon ORDER BY goal_id, position",
                     "SELECT goal_id, set_key FROM goal_required_set ORDER BY goal_id, position",
                     "SELECT goal_id, module_key FROM goal_required_module ORDER BY goal_id, position",
                     "SELECT goal_id, mode FROM goal_mode ORDER BY goal_id, position",
                     "SELECT goal_id, side FROM goal_scoring_side ORDER BY goal_id, position",
                     """
                     SELECT goal_id, title, card_label, notes, friendly_variant, tiebreaker, source_type, source_set,
                            source_credit, category, similarity_group, difficulty, bird_share, needs_review
                     FROM goal ORDER BY goal_id
                     """
                 ])
            batch.BatchCommands.Add(new NpgsqlBatchCommand(sql));

        await using var reader = await batch.ExecuteReaderAsync();

        var version = await reader.ReadAsync() ? reader.GetString(0) : throw NotSeeded();
        var icons = await ReadListsAsync(reader);
        var sets = await ReadListsAsync(reader);
        var modules = await ReadListsAsync(reader);
        var modes = await ReadListsAsync(reader);
        var sides = await ReadListsAsync(reader);

        await reader.NextResultAsync();
        var goals = new List<Goal>();

        while (await reader.ReadAsync())
        {
            var id = reader.GetString(0);
            goals.Add(new Goal
            {
                Id = id,
                Title = reader.GetString(1),
                CardLabel = reader.GetString(2),
                Notes = NullableText(3),
                FriendlyVariant = NullableText(4),
                Tiebreaker = NullableText(5),
                Source = new GoalSource
                {
                    Type = EnumText.Read<SourceType>(reader.GetString(6)),
                    Set = NullableText(7),
                    Credit = NullableText(8)
                },
                Category = reader.GetString(9),
                SimilarityGroup = reader.GetString(10),
                Difficulty = reader.IsDBNull(11) ? null : reader.GetInt16(11),
                BirdShare = reader.IsDBNull(12) ? null : reader.GetDouble(12),
                NeedsReview = reader.GetBoolean(13),
                Icons = [.. icons[id]],
                RequiresSets = [.. sets[id]],
                RequiresModules = [.. modules[id]],
                Modes = [.. modes[id].Select(EnumText.Read<GameMode>)],
                ScoringSides = [.. sides[id].Select(EnumText.Read<BoardSide>)],
                // Only approved goals are ever seeded.
                Status = GoalStatus.Approved
            });
        }

        return new CatalogSnapshot(version, goals);

        string? NullableText(int column) => reader.IsDBNull(column) ? null : reader.GetString(column);
    }

    private static async Task<ILookup<string, string>> ReadListsAsync(NpgsqlDataReader reader)
    {
        await reader.NextResultAsync();
        var rows = new List<(string GoalId, string Value)>();

        while (await reader.ReadAsync())
            rows.Add((reader.GetString(0), reader.GetString(1)));

        return rows.ToLookup(row => row.GoalId, row => row.Value);
    }

    private static InvalidOperationException NotSeeded() => new("The catalog hasn't been seeded.");
}
