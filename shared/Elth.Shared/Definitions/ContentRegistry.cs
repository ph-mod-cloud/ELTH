using System.Text.Json;
using System.Text.Json.Serialization;

namespace Elth.Shared.Definitions;

/// <summary>Immutable set of all content definitions, loaded and cross-checked from data/.</summary>
public sealed class ContentRegistry
{
    public required IReadOnlyDictionary<string, RaceDef> Races { get; init; }
    public required IReadOnlyDictionary<string, ClassDef> Classes { get; init; }
    public required IReadOnlyDictionary<string, SkillDef> Skills { get; init; }

    static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) },
    };

    /// <summary>Loads data/races, data/classes, data/skills. Throws ContentException listing every problem.</summary>
    public static ContentRegistry Load(string dataDir)
    {
        var errors = new List<string>();
        var reg = new ContentRegistry
        {
            Races = LoadDir<RaceDef>(Path.Combine(dataDir, "races"), r => r.Id, errors),
            Classes = LoadDir<ClassDef>(Path.Combine(dataDir, "classes"), c => c.Id, errors),
            Skills = LoadDir<SkillDef>(Path.Combine(dataDir, "skills"), s => s.Id, errors),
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
            if (s.OwnerType == OwnerType.Character && !Classes.ContainsKey(s.OwnerRef))
                errors.Add($"skill '{s.Id}': unknown class '{s.OwnerRef}'");
            if (s.MaxSkillLevel is < 1 or > 10) errors.Add($"skill '{s.Id}': maxSkillLevel must be 1 to 10");
        }
        // Race equality (approved): every race has the same base stat total.
        if (Races.Values.Select(r => r.BaseStats.Total).Distinct().Count() > 1)
            errors.Add("races: base stat totals differ; races must be equal in total power");
        // Placeholder names only until the owner names things (AI rule 3).
        foreach (var name in Races.Values.Select(r => r.NamePlaceholder)
                     .Concat(Classes.Values.Select(c => c.NamePlaceholder))
                     .Concat(Skills.Values.Select(s => s.NamePlaceholder)))
            if (!name.StartsWith("PLACEHOLDER_")) errors.Add($"name '{name}' must start with PLACEHOLDER_");
    }
}

public sealed class ContentException(IReadOnlyList<string> errors)
    : Exception(string.Join(Environment.NewLine, errors))
{
    public IReadOnlyList<string> Errors { get; } = errors;
}
