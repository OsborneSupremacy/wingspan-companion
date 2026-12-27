using WingspanCompanion.Domain.Generation;

namespace WingspanCompanion.Domain.Tests;

public class GoalSetGeneratorTests
{
    private static readonly GoalSetRequest Green = new() { Side = BoardSide.Green, Seed = 1 };

    private static readonly GoalSetRequest Duet = new() { Mode = GameMode.Duet, Sets = ["asia"], Seed = 1 };

    private static string[] Generate(IEnumerable<Goal> catalog, GoalSetRequest request) =>
        [.. new GoalSetGenerator(catalog).Generate(request).Goals.Select(goal => goal.Id)];

    // --- Hard rules ---

    public static TheoryData<string, Goal> UnusableGoals
    {
        get
        {
            var goal = TestGoals.Create("d-cards", "cards");
            return new TheoryData<string, Goal>
            {
                { "draft", goal with { Status = GoalStatus.Draft } },
                { "rejected", goal with { Status = GoalStatus.Rejected } },
                { "needs review", goal with { NeedsReview = true } },
                { "wrong mode", goal with { Modes = [GameMode.Duet], ScoringSides = [] } },
                { "wrong side", goal with { ScoringSides = [BoardSide.Blue] } },
                { "missing set", goal with { RequiresSets = ["asia"] } },
                { "missing module", goal with { RequiresSets = ["americas"], RequiresModules = ["hummingbirds"] } },
                { "same category", goal with { Category = "eggs" } },
                { "same similarity group", goal with { SimilarityGroup = "a-eggs" } },
                { "no goal", goal with { SimilarityGroup = Vocabulary.NoGoalGroup } }
            };
        }
    }

    /// <summary>With three good goals and one that breaks a rule, no set is possible.</summary>
    [Theory]
    [MemberData(nameof(UnusableGoals))]
    public void Generate_FourthGoalBreaksARule_Throws(string rule, Goal goal)
    {
        Goal[] catalog = [.. TestGoals.FourCategories().Take(3), goal];
        var act = () => Generate(catalog, Green with { Sets = ["americas"] });

        act.Should().Throw<GoalGenerationException>(rule).WithMessage("Not enough*");
    }

    [Fact]
    public void Generate_DuetMode_NeedsStandardGoalsToWorkOnGreen()
    {
        var goals = TestGoals.FourCategories();
        goals[3] = goals[3] with { ScoringSides = [BoardSide.Blue] };

        var act = () => Generate(goals, Duet);

        act.Should().Throw<GoalGenerationException>();
    }

    [Fact]
    public void Generate_AllowNoGoal_CanDrawIt()
    {
        var goals = TestGoals.FourCategories();
        goals[3] = goals[3] with { SimilarityGroup = Vocabulary.NoGoalGroup };

        Generate(goals, Green with { AllowNoGoal = true }).Should().Contain("d-cards");
    }

    [Fact]
    public void Generate_SourceTurnedOff_IsNotDrawn()
    {
        Goal[] goals = [.. TestGoals.FourCategories(), TestGoals.Create("fan", "powers", SourceType.Fan)];

        Generate(goals, Green with { Sources = [SourceType.Official] }).Should().NotContain("fan");
    }

    // --- Locking ---

    [Fact]
    public void Generate_LockedGoals_StayInTheirRounds()
    {
        var ids = Generate(TestGoals.RealCatalog(), Green with
        {
            Locked = new Dictionary<int, string> { [2] = "fan-odd-duck", [4] = "core-birds-forest" }
        });

        ids[1].Should().Be("fan-odd-duck");
        ids[3].Should().Be("core-birds-forest");
    }

    [Fact]
    public void Generate_RerollOneRound_ChangesOnlyThatRound()
    {
        var generator = new GoalSetGenerator(TestGoals.RealCatalog());
        var first = generator.Generate(Green).Goals;

        var second = generator.Generate(Green with
        {
            Locked = new Dictionary<int, string> { [1] = first[0].Id, [2] = first[1].Id, [4] = first[3].Id },
            Exclude = [first[2].Id]
        }).Goals;

        second[2].Id.Should().NotBe(first[2].Id);
        second.Where((_, index) => index != 2).Should().Equal(first.Where((_, index) => index != 2));
    }

    [Fact]
    public void Generate_AllRoundsLocked_ReturnsThem()
    {
        var locked = new Dictionary<int, string> { [1] = "d-cards", [2] = "c-nests", [3] = "b-food", [4] = "a-eggs" };

        Generate(TestGoals.FourCategories(), Green with { Locked = locked })
            .Should().Equal("d-cards", "c-nests", "b-food", "a-eggs");
    }

    [Fact]
    public void Generate_LockedGoalIsExcludedOrFromADisabledSource_KeepsIt()
    {
        var ids = Generate(TestGoals.RealCatalog(), Green with
        {
            Locked = new Dictionary<int, string> { [1] = "fan-odd-duck" },
            Exclude = ["fan-odd-duck"],
            Sources = [SourceType.Official]
        });

        ids[0].Should().Be("fan-odd-duck");
    }

    // --- Exclusions ---

    [Fact]
    public void Generate_ExcludedGoal_IsLeftOut()
    {
        Goal[] goals = [.. TestGoals.FourCategories(), TestGoals.Create("e-powers", "powers")];

        Generate(goals, Green with { Exclude = ["b-food"] })
            .Should().BeEquivalentTo("a-eggs", "c-nests", "d-cards", "e-powers");
    }

    [Fact]
    public void Generate_TooManyExcluded_LetsTheOldestBackInFirst()
    {
        Goal[] goals =
        [
            .. TestGoals.FourCategories(), TestGoals.Create("e-powers", "powers"), TestGoals.Create("f-habitat", "habitat")
        ];

        // Newest first. Three goals are free, so only the oldest exclusion should be relaxed.
        Generate(goals, Green with { Exclude = ["f-habitat", "b-food", "a-eggs"] })
            .Should().BeEquivalentTo("a-eggs", "c-nests", "d-cards", "e-powers");
    }

    // --- Soft rules ---

    [Fact]
    public void Generate_PrefersTotalDifficultyInRange()
    {
        string[] categories = ["eggs", "food", "nests", "cards"];
        var goals = categories.SelectMany(category => new[]
        {
            TestGoals.Create($"{category}-easy", category) with { Difficulty = 1 },
            TestGoals.Create($"{category}-hard", category) with { Difficulty = 5 }
        });
        var generator = new GoalSetGenerator(goals);

        // Only one hard goal allows a total of 8; two give 12 but break the "one goal at 5" rule. Missing
        // the range by 1 is the smaller fault.
        for (var seed = 0; seed < 20; seed++)
            generator.Generate(Green with { Seed = seed }).Goals.Sum(goal => goal.Difficulty).Should().Be(8);
    }

    [Fact]
    public void Generate_PrefersAMixOfSources()
    {
        var catalog = TestGoals.RealCatalog();
        var sources = catalog.Select(goal => goal.Source.Type).Distinct().Count();
        var generator = new GoalSetGenerator(catalog);

        for (var seed = 0; seed < 20; seed++)
            generator.Generate(Green with { Seed = seed }).Goals
                .Select(goal => goal.Source.Type).Distinct().Should().HaveCount(sources);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Generate_DuetMode_AimsForTheDuetGoalCount(int duetGoals)
    {
        var generator = new GoalSetGenerator(TestGoals.RealCatalog());

        for (var seed = 0; seed < 20; seed++)
            generator.Generate(Duet with { DuetGoals = duetGoals, Seed = seed }).Goals
                .Count(goal => goal.IsDuetOnly).Should().Be(duetGoals);
    }

    [Fact]
    public void Generate_DuetMode_PutsDuetGoalsInAnyRound()
    {
        var generator = new GoalSetGenerator(TestGoals.RealCatalog());

        Enumerable.Range(0, 50)
            .SelectMany(seed => generator.Generate(Duet with { Seed = seed }).Goals
                .Select((goal, index) => (goal, index)).Where(entry => entry.goal.IsDuetOnly).Select(entry => entry.index))
            .Distinct().Should().BeEquivalentTo([0, 1, 2, 3]);
    }

    [Fact]
    public void Generate_ArrangeByDifficulty_OrdersOnlyTheOpenRounds()
    {
        var goals = TestGoals.FourCategories();
        goals[0] = goals[0] with { Difficulty = 4 };
        goals[1] = goals[1] with { Difficulty = 1 };
        goals[2] = goals[2] with { Difficulty = 2 };
        goals[3] = goals[3] with { Difficulty = 3 };

        Generate(goals, Green with { ArrangeByDifficulty = true })
            .Should().Equal("b-food", "c-nests", "d-cards", "a-eggs");
        Generate(goals, Green with
        {
            ArrangeByDifficulty = true, Locked = new Dictionary<int, string> { [1] = "a-eggs" }
        }).Should().Equal("a-eggs", "b-food", "c-nests", "d-cards");
    }

    // --- Seeds ---

    /// <summary>
    /// The golden test. If it fails, links and seeds people have already shared would change, so only
    /// update the expected goals when that is intended.
    /// </summary>
    [Fact]
    public void Generate_FixedSeedAndCatalog_GivesFixedGoals()
    {
        string[] categories = ["eggs", "food", "nests", "cards", "powers", "habitat"];
        var goals = categories.SelectMany(category => Enumerable.Range(1, 5).Select(number =>
            TestGoals.Create($"{category}-{number}", category, (SourceType)(number % 3)) with { Difficulty = number }));

        Generate(goals, Green with { Seed = 20261226 })
            .Should().Equal("cards-2", "food-1", "nests-3", "powers-4");
    }

    [Fact]
    public void Generate_CatalogOrder_DoesNotMatter()
    {
        var catalog = TestGoals.RealCatalog();

        Generate(catalog.Reverse(), Green).Should().Equal(Generate(catalog, Green));
    }

    [Fact]
    public void Generate_NoSeed_ReturnsOneThatRepeatsTheResult()
    {
        var generator = new GoalSetGenerator(TestGoals.RealCatalog());
        var first = generator.Generate(Green with { Seed = null });

        generator.Generate(Green with { Seed = first.Seed }).Goals.Should().Equal(first.Goals);
    }

    // --- The real catalog ---

    public static TheoryData<GameMode, BoardSide?, string[], string[]> Games => new()
    {
        { GameMode.Standard, BoardSide.Green, [], [] },
        { GameMode.Standard, BoardSide.Blue, [], [] },
        { GameMode.Standard, BoardSide.Green, ["european", "oceania", "americas"], ["hummingbirds"] },
        { GameMode.Standard, BoardSide.Blue, ["european", "oceania", "americas"], [] },
        { GameMode.Duet, null, ["asia"], [] },
        { GameMode.Duet, null, ["asia", "european", "oceania", "americas"], ["hummingbirds"] }
    };

    [Theory]
    [MemberData(nameof(Games))]
    public void Generate_RealCatalog_AlwaysFollowsTheHardRules(
        GameMode mode, BoardSide? side, string[] sets, string[] modules)
    {
        var generator = new GoalSetGenerator(TestGoals.RealCatalog());

        for (var seed = 0; seed < 100; seed++)
        {
            var goals = generator.Generate(new GoalSetRequest
            {
                Mode = mode, Side = side, Sets = sets, Modules = modules, Seed = seed
            }).Goals;

            goals.Should().HaveCount(4);
            goals.Select(goal => goal.Category).Should().OnlyHaveUniqueItems();
            goals.Select(goal => goal.SimilarityGroup).Should().OnlyHaveUniqueItems();
            goals.Should().OnlyContain(goal =>
                goal.Status == GoalStatus.Approved && !goal.NeedsReview
                && goal.Modes.Contains(mode)
                && goal.RequiresSets.All(sets.Contains) && goal.RequiresModules.All(modules.Contains)
                && (goal.IsDuetOnly || goal.ScoringSides.Contains(side ?? BoardSide.Green))
                && goal.SimilarityGroup != Vocabulary.NoGoalGroup);
        }
    }

    // --- Invalid requests ---

    public static TheoryData<string, GoalSetRequest> InvalidRequests => new()
    {
        { "*side*", new GoalSetRequest() },
        { "*side*", Duet with { Side = BoardSide.Green } },
        { "Unknown set*", Green with { Sets = ["nope"] } },
        { "Unknown module*", Green with { Modules = ["nope"] } },
        { "*duet goals*", Duet with { DuetGoals = 5 } },
        { "Locked rounds*", Green with { Locked = new Dictionary<int, string> { [5] = "a-eggs" } } },
        { "Unknown goal*", Green with { Locked = new Dictionary<int, string> { [1] = "nope" } } },
        { "*too alike*", Green with { Locked = new Dictionary<int, string> { [1] = "a-eggs", [2] = "a-eggs" } } },
        { "*can't be used*", Green with { Locked = new Dictionary<int, string> { [1] = "duet" } } }
    };

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public void Generate_InvalidRequest_Throws(string message, GoalSetRequest request)
    {
        Goal[] catalog = [.. TestGoals.FourCategories(), TestGoals.CreateDuet("duet", "duet-total")];
        var act = () => Generate(catalog, request);

        act.Should().Throw<GoalGenerationException>().WithMessage(message);
    }

    /// <summary>
    /// "Eggs in bowl nests" and "Bowl-nest birds with eggs" are in different categories, but feel like the
    /// same goal.
    /// </summary>
    [Fact]
    public void Generate_RealCatalog_NeverPairsEggAndNestGoals()
    {
        var generator = new GoalSetGenerator(TestGoals.RealCatalog());

        for (var seed = 0; seed < 200; seed++)
            generator.Generate(Green with { Sets = ["core"], Seed = seed }).Goals
                .Where(goal => goal.Icons.Contains("egg") && goal.Icons.Any(icon => icon.StartsWith("nest-")))
                .Should().HaveCountLessThan(2, "seed {0}", seed);
    }
}
