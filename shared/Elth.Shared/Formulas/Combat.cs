namespace Elth.Shared.Formulas;

public enum Mode { PvE, PvP }

/// <summary>Combat formulas, docs/ELTH_DESIGN.md 2.8. Starter values for balancing.</summary>
public static class Combat
{
    public const double CritMultiplier = 1.5;
    public const double CritChanceCap = 0.5;

    public static double Mitigation(int attackerLevel, double defense, double penetration)
    {
        var k = 50 + 10 * attackerLevel;
        return k / (k + Math.Max(0, defense - penetration));
    }

    public static double ModeScalar(Mode mode, bool isCompanion) =>
        mode == Mode.PvE ? 1.0 : isCompanion ? 0.5 : 0.6;

    public static double Damage(double basePower, double scalingStat, int skillLevel, int attackerLevel,
        double defense, double penetration, bool crit, double elementMod, Mode mode, bool isCompanion) =>
        basePower * scalingStat * Skills.RankMult(skillLevel)
        * Mitigation(attackerLevel, defense, penetration)
        * (crit ? CritMultiplier : 1.0) * elementMod * ModeScalar(mode, isCompanion);

    public static double Healing(double basePower, double scalingStat, int skillLevel, bool crit, Mode mode, bool isCompanion) =>
        basePower * scalingStat * Skills.RankMult(skillLevel) * (crit ? CritMultiplier : 1.0) * ModeScalar(mode, isCompanion);
}
