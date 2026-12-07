using Elth.Shared.Formulas;

public class ProgressionTests
{
    [Fact] public void XpCurveStartsAt200() => Assert.Equal(200, Progression.XpToNext(1));

    [Fact]
    public void TwoSkillPointsPerLevelUpTo60Then0()
    {
        var total = Enumerable.Range(2, 59).Sum(Progression.SkillPointsForReaching);
        Assert.Equal(118, total);
        Assert.Equal(0, Progression.SkillPointsForReaching(1));
        Assert.Equal(0, Progression.SkillPointsForReaching(61));
    }

    [Fact]
    public void AddXpLevelsUpAndGrantsSkillPoints()
    {
        var p = CharacterProgress.New.AddXp(Progression.XpToNext(1) + Progression.XpToNext(2) + 5);
        Assert.Equal(3, p.Level);
        Assert.Equal(5, p.Xp);
        Assert.Equal(4, p.UnspentSkillPoints);
    }

    [Fact]
    public void MaxLevelGives118SkillPointsAndStopsAtCap()
    {
        var p = CharacterProgress.New.AddXp(long.MaxValue / 2);
        Assert.Equal(Progression.LevelCap, p.Level);
        Assert.Equal(118, p.UnspentSkillPoints);
    }

    [Fact] public void JpDoesNotTouchLevelOrSkillPoints() =>
        Assert.Equal(CharacterProgress.New with { Jp = 7 }, CharacterProgress.New.AddJp(7));

    [Theory]
    [InlineData(10, 10, true)] [InlineData(9, 10, false)] [InlineData(10, 9, false)]
    public void SpecializationNeedsLevel10AndJp10(int level, int jp, bool ok) =>
        Assert.Equal(ok, Progression.CanTakeSpecialization(level, jp));

    [Theory]
    [InlineData(60, 50, true)] [InlineData(59, 50, false)] [InlineData(60, 49, false)]
    public void SubSpecializationNeedsLevel60AndJp50(int level, int jp, bool ok) =>
        Assert.Equal(ok, Progression.CanTakeSubSpecialization(level, jp));

    [Fact] public void SovereignAt150() =>
        Assert.True(Progression.CanTakeSovereign(150) && !Progression.CanTakeSovereign(149));
}
