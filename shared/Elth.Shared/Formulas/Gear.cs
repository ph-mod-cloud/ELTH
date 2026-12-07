namespace Elth.Shared.Formulas;

/// <summary>
/// Gear upgrade paths (docs/INSPIRATION_MAP.md row 6): blacksmith enhancement (approved +0 to +10 rules),
/// gem sockets and tier-matched cube fusion. Server-side only; the random source is injected.
/// </summary>
public static class Gear
{
    public const int MaxEnhance = 10;
    public const int MaxSockets = 4;
    public const int LevelsPerTier = 20;

    /// <summary>Item tier from item level: 1-20 is tier 1, 21-40 tier 2, and so on. Cubes and gems must match it.</summary>
    public static int Tier(int itemLevel) => itemLevel < 1 ? throw new ArgumentOutOfRangeException(nameof(itemLevel)) : (itemLevel - 1) / LevelsPerTier + 1;

    /// <summary>Approved: 100% up to +5, then 80, 70, 60, 50, 40%.</summary>
    public static double EnhanceSuccessPct(int toLevel) => toLevel switch
    {
        >= 1 and <= 5 => 100,
        6 => 80, 7 => 70, 8 => 60, 9 => 50, 10 => 40,
        _ => throw new ArgumentOutOfRangeException(nameof(toLevel)),
    };

    /// <summary>Blacksmith gold fee for one attempt (starter value).</summary>
    public static long EnhanceGoldCost(int itemLevel, int toLevel) => 100L * itemLevel * toLevel;

    /// <summary>Approved: failure consumes materials and gold but never destroys or downgrades the item.</summary>
    public static int TryEnhance(int currentLevel, Random rng)
    {
        if (currentLevel >= MaxEnhance) throw new InvalidOperationException("item is at max enhancement");
        return rng.NextDouble() * 100 < EnhanceSuccessPct(currentLevel + 1) ? currentLevel + 1 : currentLevel;
    }

    /// <summary>Null when a cube or gem of <paramref name="materialItemLevel"/> fits the item, otherwise the reason.</summary>
    public static string? WhyMaterialDoesNotFit(int itemLevel, int materialItemLevel) =>
        Tier(itemLevel) == Tier(materialItemLevel) ? null : "material tier does not match the item tier";

    public static string? WhyCannotSocket(int sockets, int usedSockets, int itemLevel, int gemItemLevel) =>
        usedSockets >= sockets ? "no free socket" : WhyMaterialDoesNotFit(itemLevel, gemItemLevel);
}
