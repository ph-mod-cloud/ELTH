namespace Elth.Shared.Formulas;

/// <summary>Skill Level (rank) rules, docs/ELTH_DESIGN.md 2.3.4. Old skills always stay upgradeable (approved).</summary>
public static class Skills
{
    public const int MaxRank = 10;

    /// <summary>Skill Points needed to go from rank-1 to <paramref name="rank"/>. Rank 1 is free on unlock.</summary>
    public static int RankCost(int rank) => rank switch
    {
        1 => 0,
        >= 2 and <= 5 => 1,
        >= 6 and <= MaxRank => 2,
        _ => throw new ArgumentOutOfRangeException(nameof(rank)),
    };

    public static int MaxRankForLevel(int characterLevel) => characterLevel switch
    {
        < 20 => 3,
        < 40 => 6,
        < 55 => 8,
        _ => MaxRank,
    };

    public static double RankMult(int rank) =>
        rank is >= 1 and <= MaxRank ? 1 + 0.08 * (rank - 1) : throw new ArgumentOutOfRangeException(nameof(rank));

    /// <summary>Why a rank-up is refused, or null when it is allowed.</summary>
    public static string? WhyCannotRaise(int characterLevel, int unspentSkillPoints, int currentRank, int maxSkillLevel = MaxRank)
    {
        var next = currentRank + 1;
        if (next > Math.Min(maxSkillLevel, MaxRank)) return "skill is at max rank";
        if (next > MaxRankForLevel(characterLevel)) return "rank locked until a higher character level";
        if (unspentSkillPoints < RankCost(next)) return "not enough Skill Points";
        return null;
    }
}
