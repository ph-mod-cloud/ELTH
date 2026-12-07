using Elth.Shared.Formulas;

public class CombatTests
{
    [Fact]
    public void DamageMatchesHandCalculation()
    {
        // K = 50 + 10*10 = 150; mitigation = 150 / (150 + 50) = 0.75
        var d = Combat.Damage(basePower: 2, scalingStat: 100, skillLevel: 1, attackerLevel: 10,
            defense: 60, penetration: 10, crit: true, elementMod: 1.25, mode: Mode.PvE, isCompanion: false);
        Assert.Equal(2 * 100 * 0.75 * 1.5 * 1.25, d, 9);
    }

    [Fact] public void PenetrationNeverIncreasesDamagePastNoArmor() =>
        Assert.Equal(1.0, Combat.Mitigation(10, defense: 5, penetration: 50));

    [Fact]
    public void PvpScalarsApply()
    {
        Assert.Equal(0.6, Combat.ModeScalar(Mode.PvP, isCompanion: false));
        Assert.Equal(0.5, Combat.ModeScalar(Mode.PvP, isCompanion: true));
    }
}
