using Elth.Shared.Formulas;

public class CompanionTests
{
    [Fact]
    public void LevelStopsAtStageCapAndBanksXp()
    {
        var c = CompanionProgress.New.AddXp(1_000_000_000, ownerLevel: 150);
        Assert.Equal((60, 1), (c.Level, c.Stage));
        Assert.True(c.Xp > 0);
    }

    [Fact]
    public void LevelNeverExceedsOwnerPlusFive() =>
        Assert.Equal(15, CompanionProgress.New.AddXp(1_000_000_000, ownerLevel: 10).Level);

    [Fact]
    public void EvolveKeepsLevelThenBankedXpApplies()
    {
        var c = CompanionProgress.New.AddXp(1_000_000_000, ownerLevel: 150);
        var evolved = c.Evolve(hasMaterials: true, trialPassed: true);
        Assert.Equal((60, 2, c.Xp), (evolved.Level, evolved.Stage, evolved.Xp));
        var applied = evolved.AddXp(0, ownerLevel: 150);
        Assert.True(applied.Level > 60 && applied.Level <= 120);
        Assert.Equal(2, applied.Stage);
    }

    [Fact]
    public void EvolutionRequirement()
    {
        var at60 = CompanionProgress.New.AddXp(1_000_000_000, 150);
        Assert.Equal("companion level below the stage cap", Companions.WhyCannotEvolve(CompanionProgress.New, true, true));
        Assert.Equal("missing evolution materials", Companions.WhyCannotEvolve(at60, false, true));
        Assert.Equal("evolution trial not passed", Companions.WhyCannotEvolve(at60, true, false));
        Assert.Null(Companions.WhyCannotEvolve(at60, true, true));
        Assert.Equal("companion is at its final stage", Companions.WhyCannotEvolve(new(150, 0, 3), true, true));
        Assert.Throws<InvalidOperationException>(() => CompanionProgress.New.Evolve(true, true));
    }

    [Fact]
    public void LevelAndStageNeverChangeEachOther()
    {
        var rng = new Random(42);
        for (var i = 0; i < 2000; i++)
        {
            var c = new CompanionProgress(rng.Next(1, 151), rng.Next(0, 100_000), rng.Next(1, 4));
            var leveled = c.AddXp(rng.Next(0, 10_000_000), ownerLevel: rng.Next(1, 151));
            Assert.Equal(c.Stage, leveled.Stage);
            if (Companions.WhyCannotEvolve(c, true, true) is null)
                Assert.Equal(c.Level, c.Evolve(true, true).Level);
        }
    }

    [Fact]
    public void FusionRaisesEnhancementAndResetsLevelButKeepsStage()
    {
        var c = new CompanionProgress(90, 1234, 2) { Enhancement = 3 };
        var fused = c.Fuse();
        Assert.Equal((1, 0L, 2, 4), (fused.Level, fused.Xp, fused.Stage, fused.Enhancement));
        Assert.Equal(1.16, fused.EnhancementStatMult, 6);
        Assert.Throws<InvalidOperationException>(() => (c with { Enhancement = 10 }).Fuse());
    }

    [Fact]
    public void LevelingAndEvolvingNeverChangeEnhancement()
    {
        var c = CompanionProgress.New.AddXp(1_000_000_000, 150) with { Enhancement = 2 };
        Assert.Equal(2, c.AddXp(500, 150).Enhancement);
        Assert.Equal(2, c.Evolve(true, true).Enhancement);
    }

    [Fact]
    public void PocketBonusUnlocksAt40AndGrowsAt90()
    {
        var bonus = new Elth.Shared.Definitions.PocketBonus(Elth.Shared.Definitions.Stat.Power, 2, 4);
        Assert.Equal(0, CompanionExtras.PocketBonusPct(bonus, 39));
        Assert.Equal(2, CompanionExtras.PocketBonusPct(bonus, 40));
        Assert.Equal(4, CompanionExtras.PocketBonusPct(bonus, 90));
    }

    [Fact]
    public void FarmNeverLevelsAboveTheOwner() =>
        Assert.Equal(20, CompanionExtras.FarmXp(CompanionProgress.New, 1_000_000_000, ownerLevel: 20).Level);
}
