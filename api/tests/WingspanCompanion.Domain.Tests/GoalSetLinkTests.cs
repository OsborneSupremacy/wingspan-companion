using WingspanCompanion.Domain.Sharing;

namespace WingspanCompanion.Domain.Tests;

public class GoalSetLinkTests
{
    [Fact]
    public void ToQueryString_StandardGame_MatchesTheSpec() =>
        new GoalSetLink { GoalIds = ["a", "b", "c", "d"], Side = BoardSide.Green, Sets = ["core", "european"] }
            .ToQueryString().Should().Be("r1=a&r2=b&r3=c&r4=d&side=green&sets=core,european");

    [Fact]
    public void ToQueryString_DuetGame_WritesModeAndNoSide() =>
        new GoalSetLink { GoalIds = ["a", "b", "c", "d"], Mode = GameMode.Duet, Sets = ["asia"] }
            .ToQueryString().Should().Be("r1=a&r2=b&r3=c&r4=d&mode=duet&sets=asia");

    [Theory]
    [InlineData("r1=a&r2=b&r3=c&r4=d&side=blue")]
    [InlineData("r1=a&r2=b&r3=c&r4=d&side=green&sets=core,americas&modules=hummingbirds")]
    [InlineData("r1=a&r2=b&r3=c&r4=d&mode=duet&sets=asia")]
    [InlineData("r1=a%26b&r2=b&r3=c&r4=d&side=green")]
    public void TryParse_ThenToQueryString_RoundTrips(string query)
    {
        GoalSetLink.TryParse("?" + query, out var link).Should().BeTrue();

        link!.ToQueryString().Should().Be(query);
    }

    [Fact]
    public void TryParse_EncodedCommas_AreAccepted()
    {
        GoalSetLink.TryParse("r1=a&r2=b&r3=c&r4=d&side=green&sets=core%2Casia", out var link).Should().BeTrue();

        link!.Sets.Should().Equal("core", "asia");
    }

    [Theory]
    [InlineData("")]
    [InlineData("r1=a&r2=b&r3=c&side=green")]
    [InlineData("r1=a&r2=b&r3=c&r4=&side=green")]
    [InlineData("r1=a&r2=b&r3=c&r4=d")]
    [InlineData("r1=a&r2=b&r3=c&r4=d&side=red")]
    [InlineData("r1=a&r2=b&r3=c&r4=d&mode=solo&side=green")]
    [InlineData("r1=a&r2=b&r3=c&r4=d&mode=duet&side=green")]
    [InlineData("r1=a&r2=b&r3=c&r4=d&side=green&sets=nope")]
    [InlineData("r1=a&r2=b&r3=c&r4=d&side=green&modules=nope")]
    public void TryParse_Invalid_ReturnsFalse(string query) =>
        GoalSetLink.TryParse(query, out _).Should().BeFalse();
}
