using Npgsql;
using WingspanCompanion.Data;

namespace WingspanCompanion.Api.Tests;

public class CatalogStorageTests(DatabaseFixture database) : IClassFixture<DatabaseFixture>
{
    private readonly CatalogWriter _writer = new(database.Admin);

    private readonly CatalogReader _reader = new(database.Api);

    [Fact]
    public async Task Seed_ThenRead_ReturnsTheSameCatalog()
    {
        var version = await _writer.SeedAsync(DatabaseFixture.RealCatalog);

        var snapshot = await _reader.ReadAsync();

        snapshot.Version.Should().Be(version).And.Be(await _reader.ReadVersionAsync());
        snapshot.Goals.Should().BeEquivalentTo(
            DatabaseFixture.RealCatalog,
            // These stay in the repo.
            options => options.WithStrictOrderingFor(goal => goal.Icons)
                .Excluding(goal => goal.Measure).Excluding(goal => goal.Tags).Excluding(goal => goal.ReviewNotes));
    }

    [Fact]
    public async Task Seed_ChangedCatalog_UpdatesAndRemovesGoals()
    {
        var goals = DatabaseFixture.RealCatalog;
        var before = await _writer.SeedAsync(goals);
        var changed = goals[0] with { Title = "New title", Icons = ["egg"], Difficulty = 4, BirdShare = 0.25 };
        var draft = goals[1] with { Status = GoalStatus.Draft };

        var after = await _writer.SeedAsync([changed, draft]);

        after.Should().NotBe(before);
        var goal = (await _reader.ReadAsync()).Goals.Should().ContainSingle().Subject;
        goal.Should().BeEquivalentTo(changed, options => options.Excluding(g => g.Measure).Excluding(g => g.Tags));
    }

    [Fact]
    public async Task Seed_SameCatalogTwice_ChangesNothing()
    {
        var first = await _writer.SeedAsync(DatabaseFixture.RealCatalog);
        var second = await _writer.SeedAsync([.. DatabaseFixture.RealCatalog.Reverse()]);

        second.Should().Be(first);
        (await _reader.ReadAsync()).Goals.Should().HaveCount(DatabaseFixture.RealCatalog.Count);
    }

    [Fact]
    public async Task Seed_NoApprovedGoals_Throws()
    {
        var act = () => _writer.SeedAsync([]);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task ApiRole_CannotWrite()
    {
        await using var command = database.Api.CreateCommand("DELETE FROM goal");
        var act = () => command.ExecuteNonQueryAsync();

        (await act.Should().ThrowAsync<PostgresException>()).Which.SqlState.Should().Be("42501");
    }
}
