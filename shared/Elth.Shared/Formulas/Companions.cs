namespace Elth.Shared.Formulas;

/// <summary>Companion Level and Evolution Stage rules (docs/ELTH_DESIGN.md 2.4, owner decisions D5-D7).</summary>
public static class Companions
{
    public const int MaxStage = 3;
    public const int FinalLevelCap = 150;            // approved D8: matches the Sovereign level
    public const int MaxLevelsAboveOwner = 5;

    /// <summary>Level cap of a stage: Stage 1 = 60, Stage 2 = 120, Stage 3 = 150.</summary>
    public static int LevelCap(int stage) => stage switch
    {
        1 => 60,
        2 => 120,
        3 => FinalLevelCap,
        _ => throw new ArgumentOutOfRangeException(nameof(stage)),
    };

    /// <summary>Same curve as characters, x 0.6.</summary>
    public static long XpToNext(int level) => (long)Math.Floor(Progression.XpToNext(level) * 0.6);

    /// <summary>Null when evolution is allowed, otherwise the reason.</summary>
    public static string? WhyCannotEvolve(CompanionProgress c, bool hasMaterials, bool trialPassed) =>
        c.Stage >= MaxStage ? "companion is at its final stage"
        : c.Level < LevelCap(c.Stage) ? "companion level below the stage cap"
        : !hasMaterials ? "missing evolution materials"
        : !trialPassed ? "evolution trial not passed"
        : null;
}

/// <summary>
/// Companion Level and Evolution Stage are independent values: leveling never changes Stage and evolving never
/// changes Level. XP past a cap is banked in <see cref="Xp"/> and applied on the next <see cref="AddXp"/>.
/// </summary>
public readonly record struct CompanionProgress(int Level, long Xp, int Stage)
{
    public const int MaxEnhancement = 10;
    public const double StatPctPerEnhancement = 4;

    public static CompanionProgress New => new(1, 0, 1);

    /// <summary>Companion Enhancement (D13): a seventh stored value, raised only by fusion.</summary>
    public int Enhancement { get; init; }

    /// <summary>Stat multiplier from enhancement: +4% per +1.</summary>
    public double EnhancementStatMult => 1 + StatPctPerEnhancement / 100 * Enhancement;

    /// <summary>
    /// Fusion (D13): consumes another companion of the same species (checked by the caller), raises enhancement by 1
    /// and resets Companion Level and XP. Evolution Stage is unchanged.
    /// </summary>
    public CompanionProgress Fuse() =>
        Enhancement >= MaxEnhancement ? throw new InvalidOperationException("companion is at max enhancement")
        : this with { Level = 1, Xp = 0, Enhancement = Enhancement + 1 };

    /// <summary>Adds XP; levels stop at the stage cap and at owner level + 5, XP keeps accumulating.</summary>
    public CompanionProgress AddXp(long amount, int ownerLevel, int maxLevelsAboveOwner = Companions.MaxLevelsAboveOwner)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        var cap = Math.Min(Companions.LevelCap(Stage), ownerLevel + maxLevelsAboveOwner);
        var (level, xp) = (Level, Xp + amount);
        while (level < cap && xp >= Companions.XpToNext(level))
        {
            xp -= Companions.XpToNext(level);
            level++;
        }
        return this with { Level = level, Xp = xp };
    }

    /// <summary>Raises the stage only. Call <c>AddXp(0, ownerLevel)</c> afterwards to apply banked XP up to the new cap.</summary>
    public CompanionProgress Evolve(bool hasMaterials, bool trialPassed) =>
        Companions.WhyCannotEvolve(this, hasMaterials, trialPassed) is { } why
            ? throw new InvalidOperationException(why)
            : this with { Stage = Stage + 1 };
}

/// <summary>Companion extras from the reference structure (docs/INSPIRATION_MAP.md rows 10 to 14).</summary>
public static class CompanionExtras
{
    public const double MaxPocketBonusPct = 5;
    public const int PocketBonusLevel1 = 40, PocketBonusLevel2 = 90;
    public const int MountLevel = 100;

    /// <summary>Owner stat bonus in percent from a companion in the loadout.</summary>
    public static double PocketBonusPct(Definitions.PocketBonus bonus, int companionLevel) =>
        companionLevel >= PocketBonusLevel2 ? bonus.PctAt90 : companionLevel >= PocketBonusLevel1 ? bonus.PctAt40 : 0;

    public static bool CanRide(Definitions.CompanionSpeciesDef species, int companionLevel) =>
        species.Rideable && companionLevel >= MountLevel;

    /// <summary>Care farm: XP over time, never above the owner's level or the stage cap.</summary>
    public static CompanionProgress FarmXp(CompanionProgress c, long xp, int ownerLevel) =>
        c.AddXp(xp, ownerLevel, maxLevelsAboveOwner: 0);
}
