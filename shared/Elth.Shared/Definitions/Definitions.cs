namespace Elth.Shared.Definitions;

// Content definitions loaded from data/. These records are the schema:
// unknown fields and missing required fields are rejected by ContentRegistry.

public enum ClassTier { Trainee, Specialization, SubSpecialization, Sovereign }
public enum Role { Warrior, AssassinRanger, Mage, SupportHealer, Tamer, Tank }
public enum OwnerType { Character, Companion }
public enum SkillJob { Filler, Burst, Utility, Defensive, Signature, Capstone }
public enum Stat { Power, Agility, Intellect, Vitality, Spirit }
public enum Element { None, Fire, Water, Earth, Air, Light, Shadow }

public sealed record BaseStats(int Power, int Agility, int Intellect, int Vitality, int Spirit)
{
    public int Total => Power + Agility + Intellect + Vitality + Spirit;
}

public sealed record RaceDef
{
    public required string Id { get; init; }
    public required string NamePlaceholder { get; init; }
    public required BaseStats BaseStats { get; init; }
    public required string TrainingClassId { get; init; }
}

public sealed record ClassDef
{
    public required string Id { get; init; }
    public required string RaceId { get; init; }
    public required string NamePlaceholder { get; init; }
    public required ClassTier Tier { get; init; }
    public string? ParentClassId { get; init; }
    public Role[] Roles { get; init; } = [];
}

public sealed record SkillDef
{
    public required string Id { get; init; }
    public required string NamePlaceholder { get; init; }
    public required OwnerType OwnerType { get; init; }
    public required string OwnerRef { get; init; }
    public required int UnlockLevel { get; init; }
    public required SkillJob Job { get; init; }
    public required double BasePower { get; init; }
    public required Stat ScalingStat { get; init; }
    public required double Cooldown { get; init; }
    /// <summary>Meters to the target. Melee by default; bow, staff and magic skills set a longer range in data.</summary>
    public double Range { get; init; } = MeleeRange;
    public const double MeleeRange = 3;                  // proposal: standing next to the target
    public Element Element { get; init; } = Element.None;
    public int MaxSkillLevel { get; init; } = 10;
    public string? MilestoneRank5 { get; init; }
    public string? MilestoneRank10 { get; init; }
}

/// <summary>A specialization's own passive (D9). Unlocks with its class tier; see Formulas.ClassPassives.</summary>
public sealed record ClassPassiveDef
{
    public required string Id { get; init; }
    public required string NamePlaceholder { get; init; }
    public required string ClassId { get; init; }
    public required string Effect { get; init; }
    public double? StatPctPerRank { get; init; }          // stat passives; capped at Passives.PerPassiveCapPct at rank 5
    public double? InternalCooldownSeconds { get; init; } // proc passives; at least Passives.MinInternalCooldownSeconds
}
