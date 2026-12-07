using Elth.Shared.Formulas;

public class GearTests
{
    [Theory]
    [InlineData(1, 1)] [InlineData(20, 1)] [InlineData(21, 2)] [InlineData(150, 8)]
    public void Tiers(int itemLevel, int tier) => Assert.Equal(tier, Gear.Tier(itemLevel));

    [Fact]
    public void EnhancementNeverDowngrades()
    {
        var rng = new Random(3);
        for (var i = 0; i < 1000; i++)
        {
            var from = rng.Next(0, 10);
            Assert.InRange(Gear.TryEnhance(from, rng), from, from + 1);
        }
        Assert.Equal(1, Gear.TryEnhance(0, rng));                    // 100% up to +5
        Assert.Throws<InvalidOperationException>(() => Gear.TryEnhance(10, rng));
    }

    [Fact]
    public void CubesAndGemsMustMatchTheTier()
    {
        Assert.Null(Gear.WhyMaterialDoesNotFit(25, 40));
        Assert.Equal("material tier does not match the item tier", Gear.WhyMaterialDoesNotFit(25, 41));
        Assert.Equal("no free socket", Gear.WhyCannotSocket(2, 2, 25, 25));
        Assert.Null(Gear.WhyCannotSocket(2, 1, 25, 25));
    }
}
