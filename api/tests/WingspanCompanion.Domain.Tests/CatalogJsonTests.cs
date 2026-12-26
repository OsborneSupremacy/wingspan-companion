using System.Text.Json;

namespace WingspanCompanion.Domain.Tests;

public class CatalogJsonTests
{
    private const string Valid = """
        {"goals":[{"id":"x","title":"X","cardLabel":"X","source":{"type":"fan","set":null,"credit":"C"},
        "modes":["standard","duet"],"scoringSides":["green"],"category":"eggs","similarityGroup":"x",
        "measure":{"kind":"count","subject":"bird","scope":"preserve","filter":{"eggLimit":1}},"status":"approved"}]}
        """;

    [Fact]
    public void Parse_ValidFile_ReadsGoal()
    {
        var goal = CatalogJson.Parse(Valid).Should().ContainSingle().Subject;

        goal.Source.Type.Should().Be(SourceType.Fan);
        goal.Modes.Should().Equal(GameMode.Standard, GameMode.Duet);
        goal.ScoringSides.Should().Equal(BoardSide.Green);
        goal.Measure!.Filter!["eggLimit"]!.GetValue<int>().Should().Be(1);
    }

    [Theory]
    [InlineData("\"status\":\"approved\"", "\"status\":\"aproved\"")]
    [InlineData("\"status\":\"approved\"", "\"status\":1")]
    [InlineData("\"status\":\"approved\"", "\"status\":\"approved\",\"dificulty\":3")]
    [InlineData("\"title\":\"X\"", "\"title\":null")]
    [InlineData("\"title\":\"X\",", "")]
    public void Parse_Mistake_Throws(string original, string mistake)
    {
        var act = () => CatalogJson.Parse(Valid.Replace(original, mistake));

        act.Should().Throw<JsonException>();
    }
}
