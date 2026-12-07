using Elth.Shared.Formulas;

public class PassiveTests
{
    [Fact]
    public void SlotsLockedInStage1()
    {
        Assert.False(Passives.IsSlotUnlocked(1, 1));
        Assert.False(Passives.IsSlotUnlocked(2, 1));
        Assert.True(Passives.IsSlotUnlocked(1, 2));
        Assert.True(Passives.IsSlotUnlocked(2, 2));
        Assert.False(Passives.IsSlotUnlocked(3, 3));
    }

    [Fact]
    public void Slot1IsAExtraSlotIsBOrC()
    {
        Assert.True(Passives.CanEquip(1, PassiveKey.A, 2));
        Assert.False(Passives.CanEquip(1, PassiveKey.B, 2));
        Assert.True(Passives.CanEquip(2, PassiveKey.C, 2));
        Assert.False(Passives.CanEquip(2, PassiveKey.A, 3));
        Assert.False(Passives.CanEquip(2, PassiveKey.B, 1));
    }

    [Fact]
    public void RankCapRisesInStage3()
    {
        Assert.Equal("passive is at max rank for this stage", Passives.WhyCannotRaise(2, 5));
        Assert.Null(Passives.WhyCannotRaise(3, 5));
        Assert.NotNull(Passives.WhyCannotRaise(3, 8));
    }

    [Fact]
    public void Caps()
    {
        Assert.Equal(15, Passives.StatBonusPct(3, 8));
        Assert.Equal(25, Passives.TotalStatBonusPct([15, 15]));
        Assert.Equal(12, Passives.TotalStatBonusPct([3, 9]));
    }
}
