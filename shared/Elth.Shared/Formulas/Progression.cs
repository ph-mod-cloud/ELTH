namespace Elth.Shared.Formulas;

/// <summary>Character progression rules. Approved values are marked; the rest are starter values (docs/ELTH_DESIGN.md 2.3).</summary>
public static class Progression
{
    public const int LevelCap = 150;                 // approved minimum (D4); exact cap is 150 at launch (D8)
    public const int SkillPointLevelLimit = 60;      // approved: 2 Skill Points per level up to Level 60
    public const int SkillPointsPerLevel = 2;
    public const int DeathXpLossPercent = 5;         // approved D21: 5% of the XP needed for the next level

    public static long XpToNext(int level) => (long)Math.Floor(80 * Math.Pow(level, 1.9) + 120);

    /// <summary>Skill Points granted for reaching <paramref name="newLevel"/>. Level 1 grants none (118 total by Level 60).</summary>
    public static int SkillPointsForReaching(int newLevel) =>
        newLevel is >= 2 and <= SkillPointLevelLimit ? SkillPointsPerLevel : 0;

    public static bool CanTakeSpecialization(int level, int jp) => level >= 10 && jp >= 10;      // approved D2
    public static bool CanTakeSubSpecialization(int level, int jp) => level >= 60 && jp >= 50;   // approved D3
    public static bool CanTakeSovereign(int level) => level >= 150;                              // approved D4
}

/// <summary>
/// The three character-side progression values, kept separate (approved). Skill Level lives on each skill.
/// <paramref name="HighestLevel"/> only remembers the best level reached, so a level lost on death (D21) does not
/// grant its Skill Points again; 0 means "same as Level".
/// </summary>
public readonly record struct CharacterProgress(int Level, long Xp, int Jp, int UnspentSkillPoints, int HighestLevel = 0)
{
    public static CharacterProgress New => new(1, 0, 0, 0);

    public CharacterProgress AddXp(long amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        var (level, xp, sp) = (Level, Xp + amount, UnspentSkillPoints);
        var highest = Math.Max(HighestLevel, Level);
        while (level < Progression.LevelCap && xp >= Progression.XpToNext(level))
        {
            xp -= Progression.XpToNext(level);
            level++;
            if (level > highest) { sp += Progression.SkillPointsForReaching(level); highest = level; }
        }
        if (level == Progression.LevelCap) xp = 0; // shortcut: XP past the cap is dropped, revisit if a post-cap system is added
        return this with { Level = level, Xp = xp, UnspentSkillPoints = sp, HighestLevel = highest };
    }

    /// <summary>
    /// D21: dying costs 5% of the XP needed for the next level. Below that, the character drops a level and the rest
    /// comes off the previous level's bar (never below Level 1, XP 0). Skill Points and skill ranks are kept.
    /// </summary>
    public CharacterProgress ApplyDeathPenalty()
    {
        var loss = (long)Math.Ceiling(Progression.XpToNext(Level) * Progression.DeathXpLossPercent / 100.0);
        var highest = Math.Max(HighestLevel, Level);
        if (Xp >= loss) return this with { Xp = Xp - loss, HighestLevel = highest };
        if (Level == 1) return this with { Xp = 0, HighestLevel = highest };
        var xp = Math.Max(0, Progression.XpToNext(Level - 1) - (loss - Xp));
        return this with { Level = Level - 1, Xp = xp, HighestLevel = highest };
    }

    public CharacterProgress AddJp(int amount) =>
        amount < 0 ? throw new ArgumentOutOfRangeException(nameof(amount)) : this with { Jp = Jp + amount };
}
