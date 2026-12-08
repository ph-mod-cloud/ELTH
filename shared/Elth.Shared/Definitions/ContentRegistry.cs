using Elth.Shared.Formulas;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Elth.Shared.Definitions;

/// <summary>Immutable set of all content definitions, loaded and cross-checked from data/.</summary>
public sealed class ContentRegistry
{
    public required IReadOnlyDictionary<string, RaceDef> Races { get; init; }
    public required IReadOnlyDictionary<string, ClassDef> Classes { get; init; }
    public required IReadOnlyDictionary<string, SkillDef> Skills { get; init; }
    public required IReadOnlyDictionary<string, CompanionSpeciesDef> Species { get; init; }
    public required IReadOnlyDictionary<string, ClassPassiveDef> ClassPassives { get; init; }
    public required IReadOnlyDictionary<string, ItemDef> Items { get; init; }
    public required IReadOnlyDictionary<string, MonsterDef> Monsters { get; init; }
    public required IReadOnlyDictionary<string, ZoneDef> Zones { get; init; }
    public required IReadOnlyDictionary<string, DungeonDef> Dungeons { get; init; }
    public required IReadOnlyDictionary<string, BossDef> Bosses { get; init; }
    public required IReadOnlyDictionary<string, QuestDef> Quests { get; init; }

    static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) },
    };

    /// <summary>Loads every content folder under data/. Throws ContentException listing every problem.</summary>
    public static ContentRegistry Load(string dataDir)
    {
        var errors = new List<string>();
        var reg = new ContentRegistry
        {
            Races = LoadDir<RaceDef>(Path.Combine(dataDir, "races"), r => r.Id, errors),
            Classes = LoadDir<ClassDef>(Path.Combine(dataDir, "classes"), c => c.Id, errors),
            Skills = LoadDir<SkillDef>(Path.Combine(dataDir, "skills"), s => s.Id, errors),
            ClassPassives = LoadDir<ClassPassiveDef>(Path.Combine(dataDir, "passives"), p => p.Id, errors),
            Species = LoadDir<CompanionSpeciesDef>(Path.Combine(dataDir, "companions"), s => s.Id, errors),
            Items = LoadDir<ItemDef>(Path.Combine(dataDir, "items"), i => i.Id, errors),
            Monsters = LoadDir<MonsterDef>(Path.Combine(dataDir, "monsters"), m => m.Id, errors),
            Zones = LoadDir<ZoneDef>(Path.Combine(dataDir, "zones"), z => z.Id, errors),
            Dungeons = LoadDir<DungeonDef>(Path.Combine(dataDir, "dungeons"), d => d.Id, errors),
            Bosses = LoadDir<BossDef>(Path.Combine(dataDir, "bosses"), b => b.Id, errors),
            Quests = LoadDir<QuestDef>(Path.Combine(dataDir, "quests"), q => q.Id, errors),
        };
        reg.CheckReferences(errors);
        if (errors.Count > 0) throw new ContentException(errors);
        return reg;
    }

    static Dictionary<string, T> LoadDir<T>(string dir, Func<T, string> id, List<string> errors)
    {
        var result = new Dictionary<string, T>();
        if (!Directory.Exists(dir)) return result;
        foreach (var file in Directory.EnumerateFiles(dir, "*.json").Order())
        {
            T? item;
            try { item = JsonSerializer.Deserialize<T>(File.ReadAllText(file), Json); }
            catch (JsonException e) { errors.Add($"{file}: {e.Message}"); continue; }
            if (item is null) { errors.Add($"{file}: empty"); continue; }
            if (!result.TryAdd(id(item), item)) errors.Add($"{file}: duplicate id '{id(item)}'");
        }
        return result;
    }

    void CheckReferences(List<string> errors)
    {
        foreach (var r in Races.Values)
        {
            if (!Classes.TryGetValue(r.TrainingClassId, out var c) || c.Tier != ClassTier.Trainee)
                errors.Add($"race '{r.Id}': trainingClassId '{r.TrainingClassId}' is not a Trainee class");
        }
        foreach (var c in Classes.Values)
        {
            if (!Races.ContainsKey(c.RaceId)) errors.Add($"class '{c.Id}': unknown raceId '{c.RaceId}'");
            if (c.Tier != ClassTier.Trainee && (c.ParentClassId is null || !Classes.ContainsKey(c.ParentClassId)))
                errors.Add($"class '{c.Id}': needs a valid parentClassId");
        }
        foreach (var s in Skills.Values)
        {
            if (s.Range <= 0) errors.Add($"skill '{s.Id}': range must be above 0");
            if (s.OwnerType == OwnerType.Character && !Classes.ContainsKey(s.OwnerRef))
                errors.Add($"skill '{s.Id}': unknown class '{s.OwnerRef}'");
            if (s.OwnerType == OwnerType.Companion && !Species.ContainsKey(s.OwnerRef))
                errors.Add($"skill '{s.Id}': unknown species '{s.OwnerRef}'");
            if (s.OwnerType == OwnerType.Character && Classes.TryGetValue(s.OwnerRef, out var owner)
                && owner.Tier != ClassTier.Trainee && s.UnlockLevel < Formulas.ClassPassives.UnlockLevel(owner.Tier))
                errors.Add($"skill '{s.Id}': unlockLevel {s.UnlockLevel} is below its class tier's level {Formulas.ClassPassives.UnlockLevel(owner.Tier)}");
            if (s.MaxSkillLevel is < 1 or > 10) errors.Add($"skill '{s.Id}': maxSkillLevel must be 1 to 10");
        }
        CheckClassPassives(errors);
        CheckCompanions(errors);
        CheckWorld(errors);
        // Race equality (approved): every race has the same base stat total.
        if (Races.Values.Select(r => r.BaseStats.Total).Distinct().Count() > 1)
            errors.Add("races: base stat totals differ; races must be equal in total power");
        // Placeholder names only until the owner names things (AI rule 3).
        foreach (var name in Races.Values.Select(r => r.NamePlaceholder)
                     .Concat(Classes.Values.Select(c => c.NamePlaceholder))
                     .Concat(Skills.Values.Select(s => s.NamePlaceholder))
                     .Concat(ClassPassives.Values.Select(p => p.NamePlaceholder))
                     .Concat(Species.Values.Select(s => s.NamePlaceholder))
                     .Concat(Species.Values.SelectMany(s => s.Stages.Select(st => st.NamePlaceholder)))
                     .Concat(Species.Values.SelectMany(s => s.Passives.Select(p => p.NamePlaceholder)))
                     .Concat(Items.Values.Select(i => i.NamePlaceholder))
                     .Concat(Monsters.Values.Select(m => m.NamePlaceholder))
                     .Concat(Zones.Values.Select(z => z.NamePlaceholder))
                     .Concat(Dungeons.Values.Select(d => d.NamePlaceholder))
                     .Concat(Quests.Values.Select(q => q.NamePlaceholder)))
            if (!name.StartsWith("PLACEHOLDER_")) errors.Add($"name '{name}' must start with PLACEHOLDER_");
    }

    void CheckClassPassives(List<string> errors)
    {
        foreach (var p in ClassPassives.Values)
        {
            var at = $"passive '{p.Id}'";
            if (!Classes.TryGetValue(p.ClassId, out var c)) errors.Add($"{at}: unknown class '{p.ClassId}'");
            else if (c.Tier == ClassTier.Trainee) errors.Add($"{at}: Trainee classes have no passive");
            if (p.StatPctPerRank is { } pct && pct * Formulas.ClassPassives.MaxRank > Formulas.Passives.PerPassiveCapPct)
                errors.Add($"{at}: rank {Formulas.ClassPassives.MaxRank} exceeds the {Formulas.Passives.PerPassiveCapPct}% per-passive cap");
            if (p.InternalCooldownSeconds is { } icd && icd < Formulas.Passives.MinInternalCooldownSeconds)
                errors.Add($"{at}: internalCooldownSeconds must be at least {Formulas.Passives.MinInternalCooldownSeconds}");
        }
        // D10: per race 3 specializations; exactly one is the companion specialization (Tamer role) with 1
        // sub-specialization, the others have 2; every sub-specialization has exactly one Sovereign version.
        foreach (var race in Races.Values)
        {
            var specs = Classes.Values.Where(c => c.RaceId == race.Id && c.Tier == ClassTier.Specialization).ToList();
            if (specs.Count != 3) errors.Add($"race '{race.Id}': needs 3 specializations, has {specs.Count}");
            if (specs.Count(c => c.Roles.Contains(Role.Tamer)) != 1)
                errors.Add($"race '{race.Id}': needs exactly one companion specialization (Tamer role)");
            foreach (var spec in specs)
            {
                var subs = Classes.Values.Count(c => c.ParentClassId == spec.Id);
                var expected = spec.Roles.Contains(Role.Tamer) ? 1 : 2;
                if (subs != expected) errors.Add($"class '{spec.Id}': needs {expected} sub-specializations, has {subs}");
            }
        }
        foreach (var sub in Classes.Values.Where(c => c.Tier == ClassTier.SubSpecialization))
            if (Classes.Values.Count(c => c.ParentClassId == sub.Id && c.Tier == ClassTier.Sovereign) != 1)
                errors.Add($"class '{sub.Id}': needs exactly one Sovereign version");
        // D9: every specialization, sub-specialization and Sovereign class has exactly one passive of its own.
        foreach (var c in Classes.Values.Where(c => c.Tier != ClassTier.Trainee))
        {
            var count = ClassPassives.Values.Count(p => p.ClassId == c.Id);
            if (count != 1) errors.Add($"class '{c.Id}': needs exactly one passive, has {count}");
            if (!Skills.Values.Any(s => s.OwnerRef == c.Id)) errors.Add($"class '{c.Id}': has no active skills");
        }
    }

    void CheckCompanions(List<string> errors)
    {
        foreach (var sp in Species.Values)
        {
            var at = $"species '{sp.Id}'";
            if (sp.BaseStats.Total != 100) errors.Add($"{at}: base stat total must be 100 (budget), got {sp.BaseStats.Total}");
            if (!sp.UnitSkill.NamePlaceholder.StartsWith("PLACEHOLDER_")) errors.Add($"{at}: unit skill name must start with PLACEHOLDER_");
            if (sp.UnitSkill.PctAtMaxRank > Formulas.Passives.PerPassiveCapPct)
                errors.Add($"{at}: unit skill exceeds the {Formulas.Passives.PerPassiveCapPct}% per-passive cap");
            if (sp.PocketBonus.PctAt40 > sp.PocketBonus.PctAt90 || sp.PocketBonus.PctAt90 > Formulas.CompanionExtras.MaxPocketBonusPct)
                errors.Add($"{at}: pocket bonus must grow from level 40 to 90 and stay at most {Formulas.CompanionExtras.MaxPocketBonusPct}%");
            if (sp.RarityTier is < 1 or > 6) errors.Add($"{at}: rarityTier must be 1 to 6"); // D11: six tiers
            if (!sp.Stages.Select(s => s.StageIndex).SequenceEqual([1, 2, 3])) errors.Add($"{at}: stages must be exactly 1, 2, 3 in order");
            if (!sp.Passives.Select(p => p.Key).Order().SequenceEqual([PassiveKey.A, PassiveKey.B, PassiveKey.C]))
                errors.Add($"{at}: passive pool must be exactly A, B, C");
            foreach (var st in sp.Stages)
            {
                var sat = $"{at} stage {st.StageIndex}";
                if (st.StageIndex == 1 && st.Requirement is not null) errors.Add($"{sat}: Stage 1 has no evolution requirement");
                if (st.StageIndex > 1)
                {
                    if (st.Requirement is null) errors.Add($"{sat}: needs an evolution requirement");
                    if (st.ChangeChecklist is not { SilhouetteChange: true, GameplayChange: true })
                        errors.Add($"{sat}: changeChecklist must confirm silhouetteChange and gameplayChange");
                }
                if (st.StageIndex == 1 && st.PassivesUnlocked.Length > 0) errors.Add($"{sat}: passives start locked in Stage 1");
                foreach (var m in st.Requirement?.Materials ?? [])
                    if (!Items.ContainsKey(m.ItemId)) errors.Add($"{sat}: unknown material item '{m.ItemId}'");
                if (st.Requirement is { } req && !(Quests.TryGetValue(req.TrialQuestId, out var q) && q.Type == QuestType.Trial))
                    errors.Add($"{sat}: trialQuestId '{req.TrialQuestId}' is not a trial quest");
                foreach (var sk in st.SkillsUnlocked)
                    if (!Skills.TryGetValue(sk, out var skill) || skill.OwnerRef != sp.Id)
                        errors.Add($"{sat}: skill '{sk}' is not a skill of this species");
            }
            foreach (var p in sp.Passives)
            {
                var pat = $"{at} passive {p.Key}";
                if (p.StatPctPerRank is { } pct && pct * 5 > Formulas.Passives.PerPassiveCapPct)
                    errors.Add($"{pat}: rank 5 exceeds the {Formulas.Passives.PerPassiveCapPct}% per-passive cap");
                if (p.StatPctPerRank is null && !(p.InternalCooldownSeconds >= Formulas.Passives.MinInternalCooldownSeconds))
                    errors.Add($"{pat}: proc passive needs internalCooldownSeconds >= {Formulas.Passives.MinInternalCooldownSeconds}");
                foreach (var item in p.UpgradeMaterials)
                    if (!Items.ContainsKey(item)) errors.Add($"{pat}: unknown upgrade material '{item}'");
            }
        }
    }

    void CheckWorld(List<string> errors)
    {
        foreach (var i in Items.Values)
        {
            foreach (var c in i.ClassRestrictions)
                if (!Classes.ContainsKey(c)) errors.Add($"item '{i.Id}': unknown class '{c}'");
            if (i.StackSize < 1) errors.Add($"item '{i.Id}': stackSize must be at least 1");
            foreach (var r in i.RaceRestrictions)
                if (!Races.ContainsKey(r)) errors.Add($"item '{i.Id}': unknown race '{r}'");
            if ((i.Slot == ItemSlot.Weapon) != (i.Weapon is not null))
                errors.Add($"item '{i.Id}': weapon stats are required for weapons and only for weapons");
            if ((i.Slot == ItemSlot.Cube) != (i.Cube is not null))
                errors.Add($"item '{i.Id}': cube kind is required for cubes and only for cubes");
            if ((i.Slot == ItemSlot.TamingCard) != (i.SpeciesId is not null))
                errors.Add($"item '{i.Id}': speciesId is required for taming cards and only for taming cards");
            else if (i.SpeciesId is { } sp && !Species.ContainsKey(sp))
                errors.Add($"item '{i.Id}': unknown species '{sp}'");
            if (i.Sockets is < 0 or > Formulas.Gear.MaxSockets) errors.Add($"item '{i.Id}': sockets must be 0 to {Formulas.Gear.MaxSockets}");
            // Cosmetics never add power (approved monetization hard rule).
            if (i.Slot is ItemSlot.Costume or ItemSlot.Wings && i.Stats.Count > 0)
                errors.Add($"item '{i.Id}': cosmetics must not add stats");
        }
        foreach (var m in Monsters.Values)
            foreach (var sk in m.Skills)
                if (!Skills.ContainsKey(sk)) errors.Add($"monster '{m.Id}': unknown skill '{sk}'");
        foreach (var z in Zones.Values)
        {
            var at = $"zone '{z.Id}'";
            if (z.RegionRaceId is { } r && !Races.ContainsKey(r)) errors.Add($"{at}: unknown race '{r}'");
            if (z.LevelMin > z.LevelMax) errors.Add($"{at}: levelMin above levelMax");
            foreach (var s in z.MonsterSpawns)
                if (!Monsters.ContainsKey(s.MonsterId)) errors.Add($"{at}: unknown monster '{s.MonsterId}'");
            foreach (var t in z.TameableSpawns)
                if (!Species.ContainsKey(t.SpeciesId)) errors.Add($"{at}: unknown species '{t.SpeciesId}'");
            foreach (var c in z.Connections)
                if (!Zones.ContainsKey(c)) errors.Add($"{at}: unknown connected zone '{c}'");
        }
        foreach (var d in Dungeons.Values)
        {
            if (!Zones.ContainsKey(d.ZoneId)) errors.Add($"dungeon '{d.Id}': unknown zone '{d.ZoneId}'");
            foreach (var b in d.BossIds)
                if (!Bosses.ContainsKey(b)) errors.Add($"dungeon '{d.Id}': unknown boss '{b}'");
        }
        foreach (var b in Bosses.Values)
            if (!Monsters.TryGetValue(b.MonsterId, out var m) || m.Rank is not (MonsterRank.SubBoss or MonsterRank.Boss or MonsterRank.FinalBoss))
                errors.Add($"boss '{b.Id}': monsterId '{b.MonsterId}' is not a boss-rank monster");
        foreach (var q in Quests.Values)
        {
            if (!Zones.ContainsKey(q.ZoneId)) errors.Add($"quest '{q.Id}': unknown zone '{q.ZoneId}'");
            foreach (var item in q.Rewards.Items)
                if (!Items.ContainsKey(item)) errors.Add($"quest '{q.Id}': unknown reward item '{item}'");
        }
    }
}

public sealed class ContentException(IReadOnlyList<string> errors)
    : Exception(string.Join(Environment.NewLine, errors))
{
    public IReadOnlyList<string> Errors { get; } = errors;
}
