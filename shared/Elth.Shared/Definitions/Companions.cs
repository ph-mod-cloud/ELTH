using Elth.Shared.Formulas;

namespace Elth.Shared.Definitions;

// Companion content (task 5). Stage level bands and passive slot rules are fixed by approved design and live in
// Formulas/Companions.cs and Formulas/Passives.cs, so they are not repeated per species here.

public enum CombatRole { Tank, DamageDealer, Support, Healer, Control, Hybrid }

/// <summary>Combat stat block used by companions and monsters. Companion budget at Level 1, Stage 1 is 100.</summary>
public sealed record CombatStats(int Hp, int Attack, int Defense, int Resistance, int Speed)
{
    public int Total => Hp + Attack + Defense + Resistance + Speed;
}

public sealed record TamingRules
{
    public string[] Conditions { get; init; } = [];
    public required string[] PreferredMethods { get; init; }
    public string[] DislikedMethods { get; init; } = [];
    public required int MinPlayerLevel { get; init; }
}

public sealed record MaterialCost(string ItemId, int Count);

public sealed record EvolutionRequirement
{
    public required MaterialCost[] Materials { get; init; }
    public required string TrialQuestId { get; init; }
}

/// <summary>Evolution must change the silhouette AND gameplay (AI rule 7: never just bigger numbers).</summary>
public sealed record ChangeChecklist
{
    public required string[] Categories { get; init; }
    public required bool SilhouetteChange { get; init; }
    public required bool GameplayChange { get; init; }
}

public sealed record EvolutionStageDef
{
    public required int StageIndex { get; init; }
    public required string NamePlaceholder { get; init; }
    public required string Size { get; init; }
    public required string LookDescription { get; init; }
    public double StatBudgetBonusPct { get; init; }
    public EvolutionRequirement? Requirement { get; init; }      // null only for Stage 1
    public string[] SkillsUnlocked { get; init; } = [];
    public PassiveKey[] PassivesUnlocked { get; init; } = [];
    public string? SkillTreeId { get; init; }
    public ChangeChecklist? ChangeChecklist { get; init; }        // required from Stage 2
}

public sealed record PassiveDef
{
    public required PassiveKey Key { get; init; }
    public required string NamePlaceholder { get; init; }
    public required string Effect { get; init; }
    public double? StatPctPerRank { get; init; }                 // stat passives; capped at Passives.PerPassiveCapPct
    public double? InternalCooldownSeconds { get; init; }        // proc passives (no stat) need >= 8 s
    public string[] UpgradeMaterials { get; init; } = [];
}

/// <summary>Which companion gear the species wears (docs/INSPIRATION_MAP.md row 11).</summary>
public enum GearStyle { Physical, Magic, Ranged }

/// <summary>Unit skill: an aura that buffs the companion and its owner while summoned (row 10).</summary>
public sealed record UnitSkill(string NamePlaceholder, Stat Stat, double PctAtMaxRank);

/// <summary>Pocket bonus: owner stat bonus while the companion is in the loadout; unlocks at Companion Level 40, grows at 90.</summary>
public sealed record PocketBonus(Stat Stat, double PctAt40, double PctAt90);

public sealed record CompanionSpeciesDef
{
    public required string Id { get; init; }
    public required string NamePlaceholder { get; init; }
    public required string Category { get; init; }
    public required Element Element { get; init; }
    public required int RarityTier { get; init; }
    public required CombatRole CombatRole { get; init; }
    public required CombatStats BaseStats { get; init; }
    public required double GrowthPerLevelPct { get; init; }
    public required string[] IdentityAnchors { get; init; }
    public required TamingRules TamingRules { get; init; }
    public required string[] Strengths { get; init; }
    public required string[] Weaknesses { get; init; }
    public required string CombatStyle { get; init; }
    public required EvolutionStageDef[] Stages { get; init; }
    public required PassiveDef[] Passives { get; init; }
    public required UnitSkill UnitSkill { get; init; }
    public required PocketBonus PocketBonus { get; init; }
    public required GearStyle GearStyle { get; init; }
    public bool Rideable { get; init; }                         // mount from Companion Level 100 (row 12)
}
