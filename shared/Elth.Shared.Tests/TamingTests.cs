using Elth.Shared.Formulas;

public class TamingTests
{
    static double MeanAttempts(int tier, double baseProgress, bool isTamer, int seed = 7, int runs = 2000)
    {
        var rng = new Random(seed);
        var total = 0;
        for (var r = 0; r < runs; r++)
        {
            var s = TamingState.Start(tier);
            while (s.Outcome == TamingOutcome.InProgress)
            {
                s = s.Attempt(Taming.ProgressPerAttempt(baseProgress, MethodMatch.Preferred, 10, 10, isTamer, 1.0, rng), MethodMatch.Preferred);
                total++;
            }
            Assert.Equal(TamingOutcome.Tamed, s.Outcome);
        }
        return (double)total / runs;
    }

    // Expected attempt table, docs/ELTH_DESIGN.md 2.7 (preferred method, equal levels).
    [Theory]
    [InlineData(1, 20, 3, 4)] [InlineData(2, 20, 4, 5)] [InlineData(3, 20, 6, 8)]
    [InlineData(4, 20, 8, 10)] [InlineData(4, 30, 6, 7)] [InlineData(5, 30, 7, 9)]
    public void MatchesAttemptTable(int tier, double baseProgress, int tamer, int other)
    {
        Assert.InRange(MeanAttempts(tier, baseProgress, true), tamer - 1, tamer + 1);
        Assert.InRange(MeanAttempts(tier, baseProgress, false), other - 1, other + 1);
    }

    [Fact]
    public void DislikedMethodMakesCreatureFlee()
    {
        var s = TamingState.Start(5);
        for (var i = 0; i < 4; i++) s = s.Attempt(1, MethodMatch.Disliked);
        Assert.Equal(TamingOutcome.Fled, s.Outcome);
        Assert.Throws<InvalidOperationException>(() => s.Attempt(1, MethodMatch.Preferred));
    }

    [Fact]
    public void LevelRules()
    {
        Assert.Equal(1.2, Taming.LevelFactor(1, 100));
        Assert.Equal(0.25, Taming.LevelFactor(100, 1));
        Assert.True(Taming.MeetsLevelGate(25, 30, isTamer: true));
        Assert.False(Taming.MeetsLevelGate(25, 30, isTamer: false));
    }

    [Fact]
    public void SameSeedSameResult() => Assert.Equal(MeanAttempts(3, 20, true, seed: 1), MeanAttempts(3, 20, true, seed: 1));
}
