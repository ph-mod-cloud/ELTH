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
