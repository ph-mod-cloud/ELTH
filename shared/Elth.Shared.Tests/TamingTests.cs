using Elth.Shared.Formulas;

public class TamingTests
{
    [Theory]
    [InlineData(1, 65)] [InlineData(3, 20)] [InlineData(6, 2)]
    public void BaseChanceByTier(int tier, double pct) => Assert.Equal(pct, Taming.ChancePct(tier, 1, 1, false), 6);

    [Fact]
    public void SkillCardAndTamerRaiseTheChanceUpToTheCap()
    {
        var plain = Taming.ChancePct(4, 1, 1, false);
        Assert.True(Taming.ChancePct(4, 5, 1, false) > plain);
        Assert.True(Taming.ChancePct(4, 1, 3, false) > plain);
        Assert.Equal(plain * 1.3, Taming.ChancePct(4, 1, 1, true), 6);
        Assert.Equal(95, Taming.ChancePct(1, 20, 10, true));
    }

    [Fact]
    public void CardsMergeOnlyAtTheSameLevel()
    {
        Assert.Equal(2, Taming.MergeCards(1, 1));
        Assert.Throws<InvalidOperationException>(() => Taming.MergeCards(1, 2));
        Assert.Throws<InvalidOperationException>(() => Taming.MergeCards(10, 10));
    }

    [Fact]
    public void LosingOrTimingOutTheFightFails()
    {
        var rng = new Random(1);
        Assert.Equal(TamingOutcome.FailedFight, Taming.Resolve(1, 1, 1, false, creatureDefeated: false, 10, rng));
        Assert.Equal(TamingOutcome.FailedFight, Taming.Resolve(1, 1, 1, false, creatureDefeated: true, 61, rng));
    }

    [Theory]
    [InlineData(1, false)] [InlineData(4, true)] [InlineData(6, false)]
    public void SuccessRateMatchesTheChance(int tier, bool tamer)
    {
        var rng = new Random(7);
        const int runs = 20_000;
        var tamed = Enumerable.Range(0, runs).Count(_ => Taming.Resolve(tier, 1, 1, tamer, true, 30, rng) == TamingOutcome.Tamed);
        Assert.InRange(tamed * 100.0 / runs, Taming.ChancePct(tier, 1, 1, tamer) - 1, Taming.ChancePct(tier, 1, 1, tamer) + 1);
    }

    [Fact]
    public void LevelRules()
    {
        Assert.True(Taming.MeetsLevelGate(25, 30, isTamer: true));
        Assert.False(Taming.MeetsLevelGate(25, 30, isTamer: false));
    }
}
