namespace Elth.Shared.Formulas;

public enum PassiveKey { A, B, C }

/// <summary>Companion passive slot rules (docs/ELTH_DESIGN.md 2.4 "Passive rules").</summary>
public static class Passives
{
    public const double PerPassiveCapPct = 15;
    public const double GlobalCapPct = 25;
    public const double MinInternalCooldownSeconds = 8;

    /// <summary>Both slots stay locked in Stage 1 and unlock with Stage 2 (the owner's "second evolution").</summary>
    public static bool IsSlotUnlocked(int slot, int stage) => slot is 1 or 2 && stage >= 2;

    /// <summary>Slot 1 holds passive A; the extra slot 2 holds B or C.</summary>
    public static bool CanEquip(int slot, PassiveKey key, int stage) =>
        IsSlotUnlocked(slot, stage) && (slot == 1 ? key == PassiveKey.A : key != PassiveKey.A);

    /// <summary>Ranks 1 to 5; Stage 3 raises the cap to 8.</summary>
    public static int MaxRank(int stage) => stage >= 3 ? 8 : 5;

    /// <summary>Null when the passive can rank up, otherwise the reason.</summary>
    public static string? WhyCannotRaise(int stage, int currentRank) =>
        currentRank >= MaxRank(stage) ? "passive is at max rank for this stage" : null;

    /// <summary>One stat passive's bonus in percent, capped per passive.</summary>
    public static double StatBonusPct(double pctPerRank, int rank) => Math.Min(pctPerRank * rank, PerPassiveCapPct);

    /// <summary>All passives on one stat combined, capped globally.</summary>
    public static double TotalStatBonusPct(IEnumerable<double> bonusesPct) => Math.Min(bonusesPct.Sum(), GlobalCapPct);
}

/// <summary>
/// Specialization passives (D9, recommended option, pending owner confirmation): one passive per class tier,
/// unlocked with the tier, ranks 1 to 5 raised with the same Skill Points as active skills.
/// </summary>
public static class ClassPassives
{
    public const int MaxRank = 5;

    public static int UnlockLevel(Definitions.ClassTier tier) => tier switch
    {
        Definitions.ClassTier.Specialization => 10,
        Definitions.ClassTier.SubSpecialization => 60,
        Definitions.ClassTier.Sovereign => 150,
        _ => throw new ArgumentOutOfRangeException(nameof(tier), "Trainee classes have no passive"),
    };

    /// <summary>Rank 1 is free on unlock; ranks 2 to 5 cost 1 Skill Point each.</summary>
    public static int RankCost(int rank) => rank switch
    {
        1 => 0,
        >= 2 and <= MaxRank => 1,
        _ => throw new ArgumentOutOfRangeException(nameof(rank)),
    };

    /// <summary>Null when the passive can rank up, otherwise the reason.</summary>
    public static string? WhyCannotRaise(int unspentSkillPoints, int currentRank) =>
        currentRank >= MaxRank ? "passive is at max rank"
        : unspentSkillPoints < RankCost(currentRank + 1) ? "not enough Skill Points"
        : null;
}
