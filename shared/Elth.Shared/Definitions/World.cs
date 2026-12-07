namespace Elth.Shared.Definitions;

// World content (task 6). Balance constants stay in Formulas/*.cs (tested code) until the balance audit needs them as data.

public enum ItemSlot { Material, Weapon, Head, Chest, Hands, Legs, Feet, Accessory }
public enum BindRule { None, OnPickup, OnEquip }
public enum MonsterRank { Normal, Elite, Miniboss, Boss }
public enum QuestType { Story, Class, Trial, Side }

public sealed record ItemDef
{
    public required string Id { get; init; }
    public required string NamePlaceholder { get; init; }
    public required ItemSlot Slot { get; init; }
    public required int ItemRarity { get; init; }
    public int ItemLevel { get; init; } = 1;
    public int RequiredLevel { get; init; } = 1;
    public string[] ClassRestrictions { get; init; } = [];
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
