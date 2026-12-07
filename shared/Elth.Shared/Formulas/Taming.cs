namespace Elth.Shared.Formulas;

public enum MethodMatch { Preferred, Neutral, Disliked }

/// <summary>Progress-based taming (docs/ELTH_DESIGN.md 2.7). Runs on the server only; the random source is injected.</summary>
public static class Taming
{
    public const double TamerMult = 1.3;
    public const int AgitationLimit = 100;
    public const int TamerLevelAllowance = 5;

    /// <summary>Progress required by rarity tier T1-T5.</summary>
    public static int ProgressRequired(int tier) => tier switch
    {
        1 => 100, 2 => 150, 3 => 220, 4 => 300, 5 => 400,
        _ => throw new ArgumentOutOfRangeException(nameof(tier)),
    };

    public static double MatchMult(MethodMatch m) => m switch
    {
        MethodMatch.Preferred => 1.5, MethodMatch.Neutral => 1.0, _ => 0.5,
    };

    public static int AgitationPerAttempt(MethodMatch m) => m switch
    {
        MethodMatch.Preferred => 8, MethodMatch.Neutral => 12, _ => 25,
    };

    public static double LevelFactor(int creatureLevel, int playerLevel) =>
        Math.Clamp(1 - 0.05 * (creatureLevel - playerLevel), 0.25, 1.2);

    /// <summary>Level gate for level-gated creatures: player level >= creature level (Tamer: creature level - 5).</summary>
    public static bool MeetsLevelGate(int playerLevel, int creatureLevel, bool isTamer) =>
        playerLevel >= creatureLevel - (isTamer ? TamerLevelAllowance : 0);

    /// <param name="conditionMod">1.0 normally, up to 1.25 under a bonus condition.</param>
    public static double ProgressPerAttempt(double baseProgress, MethodMatch match, int creatureLevel, int playerLevel,
        bool isTamer, double conditionMod, Random rng) =>
        baseProgress * MatchMult(match) * LevelFactor(creatureLevel, playerLevel) * (isTamer ? TamerMult : 1.0)
        * Math.Clamp(conditionMod, 1.0, 1.25) * (0.85 + 0.3 * rng.NextDouble());
}

public enum TamingOutcome { InProgress, Tamed, Fled }

/// <summary>One player's taming state on one creature instance.</summary>
public readonly record struct TamingState(double Progress, int Agitation, int Required)
{
    public static TamingState Start(int tier) => new(0, 0, Taming.ProgressRequired(tier));

    public TamingOutcome Outcome =>
        Progress >= Required ? TamingOutcome.Tamed
        : Agitation >= Taming.AgitationLimit ? TamingOutcome.Fled
        : TamingOutcome.InProgress;

    public TamingState Attempt(double progressGain, MethodMatch match) =>
        Outcome != TamingOutcome.InProgress
            ? throw new InvalidOperationException("taming already ended")
            : this with { Progress = Progress + progressGain, Agitation = Agitation + Taming.AgitationPerAttempt(match) };
}
