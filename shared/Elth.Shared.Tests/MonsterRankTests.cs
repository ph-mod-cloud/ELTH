using Elth.Shared.Definitions;
using Elth.Shared.Formulas;

public class MonsterRankTests
{
    [Fact]
    public void RanksChainAsTheOwnerDefined()
    {
        Assert.Equal(5 * MonsterRanks.Multiplier(MonsterRank.Normal), MonsterRanks.Multiplier(MonsterRank.Elite));
        Assert.Equal(3 * MonsterRanks.Multiplier(MonsterRank.Elite), MonsterRanks.Multiplier(MonsterRank.SubBoss));
        Assert.Equal(5 * MonsterRanks.Multiplier(MonsterRank.SubBoss), MonsterRanks.Multiplier(MonsterRank.Boss));
        Assert.Equal(2 * MonsterRanks.Multiplier(MonsterRank.Boss), MonsterRanks.Multiplier(MonsterRank.FinalBoss));
    }

    [Fact]
    public void XpAndJpScaleWithRank()
    {
        Assert.Equal(5 * MonsterRanks.JpForKill(30, MonsterRank.Normal), MonsterRanks.JpForKill(30, MonsterRank.Elite));
        Assert.Equal(150 * MonsterRanks.XpForKill(30, MonsterRank.Normal), MonsterRanks.XpForKill(30, MonsterRank.FinalBoss));
        Assert.Equal(15_000, MonsterRanks.Scale(1_000, MonsterRank.SubBoss));
    }
}
