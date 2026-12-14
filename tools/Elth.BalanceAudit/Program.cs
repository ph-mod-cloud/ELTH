using System.Text.Json;
using System.Text.Json.Serialization;
using Elth.Shared.Definitions;
using Elth.Shared.Formulas;

namespace Elth.BalanceAudit;

/// <summary>
/// Elth Balance Audit Tool
///
/// Generates a marginal value report for each skill at Level 10 (Trainee specialization),
/// showing the damage/ effectiveness per Skill Point invested.
///
/// CI runs this in report-only mode: never fails the build.
/// Usage: dotnet run --project tools/Elth.BalanceAudit [dataDir]  (default: ./data)
/// </summary>
internal class Program
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) }
    };

    private static void Main(string[] args)
    {
        // Data directory argument (defaults to "data" relative to current directory)
        var dataDir = args.Length > 0 ? args[0] : "data";

        // Level 10 is the first specialization threshold (approved D2: Level 10 + JP 10)
        const int level = 10;
        const int unspentSkillPoints = 4; // 2 SP per level × 2 levels from progression

        // Report header
        Console.WriteLine("=== ELTH Balance Audit Report ===");
        Console.WriteLine($"Level: {level} (Trainee → Specialization at L10+JP10)");
        Console.WriteLine($"Skill Points available: {unspentSkillPoints}");
        Console.WriteLine();

        // Load all skills from data/skills/
        var skills = LoadSkills(dataDir);
        var skillReports = AuditSkills(skills, level, unspentSkillPoints);

        // Output each skill's marginal value
        Console.WriteLine($"{"Skill".PadRight(40)} {"SP/Rank".PadRight(10)} {"Marginal Dps".PadRight(14)} {"Notes"}");
        Console.WriteLine(new string('-', 90));

        foreach (var report in skillReports)
        {
            Console.WriteLine($"{report.SkillName.PadRight(40)} {report.RankCost.ToString().PadLeft(8)} {report.DamagePerSkillPoint.ToString("F2").PadRight(14)} {report.Notes}");
        }

        Console.WriteLine();
        Console.WriteLine("=== End of Balance Audit Report ===");
        Console.WriteLine("(CI runs this in report-only mode; build never fails from audit output)");

        Environment.Exit(0);
    }

    private static List<SkillDef> LoadSkills(string dataDir)
    {
        var skills = new List<SkillDef>();
        var skillsDir = Path.Combine(dataDir, "skills");

        if (!Directory.Exists(skillsDir))
            return skills;

        foreach (var file in Directory.GetFiles(skillsDir, "*.json", SearchOption.TopDirectoryOnly))
        {
            try
            {
                var json = File.ReadAllText(file);
                var skill = JsonSerializer.Deserialize<SkillDef>(json, JsonOptions);
                if (skill != null)
                    skills.Add(skill);
            }
            catch
            {
                // Skip malformed files
            }
        }

        return skills;
    }

    private static List<SkillReport> AuditSkills(List<SkillDef> skills, int level, int unspentSkillPoints)
    {
        var reports = new List<SkillReport>();

        // Stats for character (placeholder values - would come from race/class data in full implementation)
        const double power = 10.0;
        const double vitality = 10.0;
        const double agility = 10.0;
        const double intellect = 10.0;

        foreach (var skill in skills.OrderBy(s => s.Id))
        {
            var report = AuditSingleSkill(skill, level, unspentSkillPoints, power, vitality, agility, intellect);
            if (report != null)
                reports.Add(report);
        }

        return reports;
    }

    private static SkillReport? AuditSingleSkill(
        SkillDef skill,
        int level,
        int unspentSkillPoints,
        double power,
        double vitality,
        double agility,
        double intellect)
    {
        // Only analyze skills unlocked at Level 10 or earlier
        if (skill.UnlockLevel > level)
            return null;

        // Calculate marginal damage from rank 1 → 2 (most common upgrade path)
        int costToRank2 = Skills.RankCost(2); // 1 SP

        if (costToRank2 > unspentSkillPoints)
            return null; // Can't afford the upgrade at this level

        // Base stats for damage calculation
        double scalingStatValue = skill.ScalingStat switch
        {
            Stat.Power => power,
            Stat.Agility => agility,
            Stat.Intellect => intellect,
            Stat.Vitality => vitality,
            Stat.Spirit => 0, // Not used in damage calculation
            _ => 0
        };

        // Calculate damage at rank 1 and rank 2
        double damageRank1 = CalculateSkillDamage(skill, level, 1, scalingStatValue);
        double damageRank2 = CalculateSkillDamage(skill, level, 2, scalingStatValue);
        double marginalDamage = damageRank2 - damageRank1;

        double damagePerSkillPoint = costToRank2 > 0 ? marginalDamage / costToRank2 : 0;

        return new SkillReport
        {
            SkillName = skill.NamePlaceholder,
            RankCost = costToRank2,
            DamagePerSkillPoint = damagePerSkillPoint,
            Notes = $"Rank 1→2 at L{level}; basePower={skill.BasePower}; {skill.Job}"
        };
    }

    private static double CalculateSkillDamage(SkillDef skill, int level, int rank, double scalingStatValue)
    {
        // Base damage formula inspired by progression: scales with level
        // At level 1: base = 5, at level 10: base ≈ 13
        double baseDamage = 5.0 + (level * 0.8);

        // Apply skill's base power multiplier
        baseDamage *= skill.BasePower;

        // Apply stat scaling
        double statComponent = 1.0 + (scalingStatValue / 100.0);

        // Apply rank multiplier
        double rankMult = Skills.RankMult(rank);

        // Apply mitigation (PvE default defense = 0)
        double mitigation = Combat.Mitigation(level, 0, 0);

        return baseDamage * statComponent * rankMult * mitigation;
    }
}

/// <summary>
/// Report for a single skill's balance audit.
/// </summary>
internal class SkillReport
{
    public string SkillName { get; set; } = "";
    public int RankCost { get; set; }
    public double DamagePerSkillPoint { get; set; }
    public string Notes { get; set; } = "";
}