namespace Elth.Shared.Formulas;

/// <summary>Character progression rules. Approved values are marked; the rest are starter values (docs/ELTH_DESIGN.md 2.3).</summary>
public static class Progression
{
    public const int LevelCap = 150;                 // approved minimum (D4); exact cap is 150 at launch (D8)
    public const int SkillPointLevelLimit = 60;      // approved: 2 Skill Points per level up to Level 60
    public const int SkillPointsPerLevel = 2;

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
/// </summary>
public readonly record struct CharacterProgress(int Level, long Xp, int Jp, int UnspentSkillPoints)
{
    public static CharacterProgress New => new(1, 0, 0, 0);

    public CharacterProgress AddXp(long amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        var (level, xp, sp) = (Level, Xp + amount, UnspentSkillPoints);
        while (level < Progression.LevelCap && xp >= Progression.XpToNext(level))
        {
            xp -= Progression.XpToNext(level);
            level++;
            sp += Progression.SkillPointsForReaching(level);
        }
        if (level == Progression.LevelCap) xp = 0; // shortcut: XP past the cap is dropped, revisit if a post-cap system is added
        return this with { Level = level, Xp = xp, UnspentSkillPoints = sp };
    }

    public CharacterProgress AddJp(int amount) =>
        amount < 0 ? throw new ArgumentOutOfRangeException(nameof(amount)) : this with { Jp = Jp + amount };
}
