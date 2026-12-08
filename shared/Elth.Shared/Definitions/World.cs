namespace Elth.Shared.Definitions;

// World content (task 6). Balance constants stay in Formulas/*.cs (tested code) until the balance audit needs them as data.

// Equipment slots and item kinds follow the reference structure (docs/INSPIRATION_MAP.md rows 4 to 6).
public enum ItemSlot
{
    Material, Weapon, Head, Chest, Hands, Legs, Feet, Accessory,
    Offhand, Belt, Ring, Earring, Necklace, Mask, Cape, Costume, Wings,   // equipment and cosmetics
    Gem, Cube, TamingCard,                                              // upgrade and taming items
}

/// <summary>Twelve weapon types: one- and two-handed sword, mace, staff and axe, plus dagger, spear, crossbow and bow.</summary>
public enum WeaponType { Sword1H, Sword2H, Mace1H, Mace2H, Staff1H, Staff2H, Axe1H, Axe2H, Dagger, Spear, Crossbow, Bow }
public enum CubeKind { Damage, Defense }

/// <summary>Every weapon has attack speed (attacks per second), physical damage and magic damage.</summary>
public sealed record WeaponStats(WeaponType Type, double AttackSpeed, int PhysicalDamage, int MagicDamage);
public enum BindRule { None, OnPickup, OnEquip }
/// <summary>
/// Monster ranks (D15): Normal (world), Elite (dungeon "++"), SubBoss ("**"), Boss (main dungeon boss),
/// FinalBoss (last dungeon boss). Multipliers are in Formulas.MonsterRanks.
/// </summary>
public enum MonsterRank { Normal, Elite, SubBoss, Boss, FinalBoss }
public enum QuestType { Story, Class, Trial, Side }

public sealed record ItemDef
{
    public required string Id { get; init; }
    public required string NamePlaceholder { get; init; }
    public required ItemSlot Slot { get; init; }
    public required int ItemRarity { get; init; }
    public int ItemLevel { get; init; } = 1;
    public int RequiredLevel { get; init; } = 1;
    public string[] RaceRestrictions { get; init; } = [];
    public string[] ClassRestrictions { get; init; } = [];
    public WeaponStats? Weapon { get; init; }            // required for weapons only
    public int Sockets { get; init; }                    // gem sockets, 0 to 4
    public CubeKind? Cube { get; init; }                 // cubes only
    public string? SpeciesId { get; init; }              // taming cards only
    public double? DurationHours { get; init; }          // temporary cosmetics (for example wings)
    public Dictionary<Stat, int> Stats { get; init; } = [];
    public BindRule BindRule { get; init; } = BindRule.None;
    public int StackSize { get; init; } = 1;
    public bool Enhanceable { get; init; }
}

public sealed record MonsterDef
{
    public required string Id { get; init; }
    public required string NamePlaceholder { get; init; }
    public required int Level { get; init; }
    public required MonsterRank Rank { get; init; }
    public required CombatStats Stats { get; init; }
    public string[] Skills { get; init; } = [];
    /// <summary>Aggressive monsters attack players who come near; the rest only fight back when hit.</summary>
    public bool Aggressive { get; init; }
}

public sealed record MonsterSpawn(string MonsterId, int Count, int RespawnSeconds);

public sealed record TameableSpawn
{
    public required string SpeciesId { get; init; }
    public required int LevelMin { get; init; }
    public required int LevelMax { get; init; }
    public string[] Conditions { get; init; } = [];
    public required int RespawnSeconds { get; init; }
}

public sealed record ZoneDef
{
    public required string Id { get; init; }
    public required string NamePlaceholder { get; init; }
    public string? RegionRaceId { get; init; }
    public required int LevelMin { get; init; }
    public required int LevelMax { get; init; }
    public required string Biome { get; init; }
    public MonsterSpawn[] MonsterSpawns { get; init; } = [];
    public TameableSpawn[] TameableSpawns { get; init; } = [];
    public string[] Connections { get; init; } = [];
}

public sealed record DungeonDef
{
    public required string Id { get; init; }
    public required string NamePlaceholder { get; init; }
    public required string ZoneId { get; init; }
    public required int LevelMin { get; init; }
    public required int LevelMax { get; init; }
    public int PartySize { get; init; } = 5;
    public required string[] BossIds { get; init; }
}

public sealed record BossPhase(int StartsBelowHpPct, string[] Mechanics);

public sealed record BossDef
{
    public required string Id { get; init; }
    public required string MonsterId { get; init; }
    public required BossPhase[] Phases { get; init; }
    public required string[] RoleChecks { get; init; }
    public required string CompanionMechanic { get; init; }
}

public sealed record QuestRewards
{
    public long Xp { get; init; }
    public int Jp { get; init; }
    public long Gold { get; init; }
    public string[] Items { get; init; } = [];
}

public sealed record QuestDef
{
    public required string Id { get; init; }
    public required string NamePlaceholder { get; init; }
    public required string ZoneId { get; init; }
    public required QuestType Type { get; init; }
    public required QuestRewards Rewards { get; init; }
}
