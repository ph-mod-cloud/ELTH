namespace Elth.Shared.Formulas;

/// <summary>
/// Card, fight and chance taming (D12; starter numbers in docs/INSPIRATION_MAP.md section 5).
/// Runs on the server only; the random source is injected.
/// </summary>
public static class Taming
{
    public const double TamerMult = 1.3;               // approved Tamer advantage
    public const double MaxChancePct = 95;
    public const double SkillRankMult = 1.03;          // per taming skill rank above 1
    public const double CardLevelMult = 1.05;          // per card level above +1
    public const int MaxCardLevel = 10;
    public const double FightTimeLimitSeconds = 60;
    public const int TamerLevelAllowance = 5;

    /// <summary>Base success chance by companion rarity tier T1 to T6 (D11).</summary>
    public static double BaseChancePct(int tier) => tier switch
    {
        1 => 65, 2 => 45, 3 => 20, 4 => 8, 5 => 4, 6 => 2,
        _ => throw new ArgumentOutOfRangeException(nameof(tier)),
    };

    public static double ChancePct(int tier, int skillRank, int cardLevel, bool isTamer)
    {
        if (skillRank < 1) throw new ArgumentOutOfRangeException(nameof(skillRank));
        if (cardLevel is < 1 or > MaxCardLevel) throw new ArgumentOutOfRangeException(nameof(cardLevel));
        var chance = BaseChancePct(tier) * Math.Pow(SkillRankMult, skillRank - 1) * Math.Pow(CardLevelMult, cardLevel - 1)
                     * (isTamer ? TamerMult : 1.0);
        return Math.Min(chance, MaxChancePct);
    }

    /// <summary>Two cards of the same species and level +N merge into one card of +N+1.</summary>
    public static int MergeCards(int levelA, int levelB) =>
        levelA != levelB ? throw new InvalidOperationException("cards must have the same level")
        : levelA >= MaxCardLevel ? throw new InvalidOperationException("card is at max level")
        : levelA + 1;

    /// <summary>Level gate for level-gated creatures: player level >= creature level (Tamer: creature level - 5).</summary>
    public static bool MeetsLevelGate(int playerLevel, int creatureLevel, bool isTamer) =>
        playerLevel >= creatureLevel - (isTamer ? TamerLevelAllowance : 0);

    /// <summary>
    /// Ends a taming attempt. The card is consumed on every failure; on success it turns active.
    /// The chance is rolled only when the player defeated the creature within the time limit.
    /// </summary>
    public static TamingOutcome Resolve(int tier, int skillRank, int cardLevel, bool isTamer,
        bool creatureDefeated, double fightSeconds, Random rng) =>
        !creatureDefeated || fightSeconds > FightTimeLimitSeconds ? TamingOutcome.FailedFight
        : rng.NextDouble() * 100 < ChancePct(tier, skillRank, cardLevel, isTamer) ? TamingOutcome.Tamed
        : TamingOutcome.FailedRoll;
}

public enum TamingOutcome { Tamed, FailedRoll, FailedFight }
