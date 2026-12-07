using Elth.Shared.Definitions;

namespace Elth.Shared.Formulas;

/// <summary>
/// Owner decisions D14 and D15 (2026-12-07). Each rank multiplies HP, damage, XP and JP of a normal monster of the
/// same level: Elite ("++") x5, SubBoss ("**") = 3 x Elite, Boss = 5 x SubBoss, FinalBoss = 2 x Boss.
/// JP comes from quests and from monster kills, scaled the same way.
/// </summary>
public static class MonsterRanks
{
    public static int Multiplier(MonsterRank rank) => rank switch
    {
        MonsterRank.Normal => 1,
        MonsterRank.Elite => 5,
        MonsterRank.SubBoss => 15,
        MonsterRank.Boss => 75,
        MonsterRank.FinalBoss => 150,
        _ => throw new ArgumentOutOfRangeException(nameof(rank)),
    };

    // Starter values for a normal monster of a given level (proposal numbers for balancing).
    public static long BaseXp(int monsterLevel) => 10 + 5L * monsterLevel;
    public static int BaseJp(int monsterLevel) => 1 + monsterLevel / 20;

    public static long XpForKill(int monsterLevel, MonsterRank rank) => BaseXp(monsterLevel) * Multiplier(rank);
    public static int JpForKill(int monsterLevel, MonsterRank rank) => BaseJp(monsterLevel) * Multiplier(rank);

    // Starter values (proposal): a normal monster's max HP and the damage of one basic hit, before the rank multiplier.
    public static long BaseHp(int monsterLevel) => 100 + 10L * monsterLevel;
    public static long BaseHitDamage(int monsterLevel) => 5 + monsterLevel;

    /// <summary>HP or damage of a ranked monster from the normal value.</summary>
    public static long Scale(long normalValue, MonsterRank rank) => normalValue * Multiplier(rank);
}
