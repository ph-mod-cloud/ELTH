using Elth.Shared.Formulas;

public class SkillTests
{
    [Fact] public void MaxingOneSkillCosts14() => Assert.Equal(14, Enumerable.Range(1, 10).Sum(Skills.RankCost));

    [Theory]
    [InlineData(1, 3)] [InlineData(19, 3)] [InlineData(20, 6)] [InlineData(40, 8)] [InlineData(55, 10)]
    public void RankCapsByLevel(int level, int cap) => Assert.Equal(cap, Skills.MaxRankForLevel(level));

    [Fact] public void Rank10Is172Percent() => Assert.Equal(1.72, Skills.RankMult(10), 10);

    [Fact]
    public void RaiseRules()
    {
        Assert.Null(Skills.WhyCannotRaise(characterLevel: 1, unspentSkillPoints: 1, currentRank: 1));
        Assert.Equal("rank locked until a higher character level", Skills.WhyCannotRaise(1, 5, 3));
        Assert.Equal("not enough Skill Points", Skills.WhyCannotRaise(60, 1, 5));
        Assert.Equal("skill is at max rank", Skills.WhyCannotRaise(60, 9, 10));
    }
}
