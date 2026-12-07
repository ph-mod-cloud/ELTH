using Elth.Shared.Definitions;

public class ContentTests
{
    internal static string RepoData()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "data"))) dir = dir.Parent;
        return Path.Combine(dir!.FullName, "data");
    }

    [Fact]
    public void RepoDataLoads()
    {
        var reg = ContentRegistry.Load(RepoData());
        Assert.NotEmpty(reg.Races);
        Assert.All(reg.Skills.Values, s => Assert.True(reg.Classes.ContainsKey(s.OwnerRef) || reg.Species.ContainsKey(s.OwnerRef)));
        Assert.NotEmpty(reg.Species);
        Assert.NotEmpty(reg.Items);
        Assert.NotEmpty(reg.Monsters);
        Assert.NotEmpty(reg.Zones);
        Assert.NotEmpty(reg.Dungeons);
        Assert.NotEmpty(reg.Bosses);
        Assert.NotEmpty(reg.Quests);
    }

    /// <summary>Copies the repo data to a temp folder, applies <paramref name="edit"/> to one file, and returns the load errors.</summary>
    static IReadOnlyList<string> ErrorsAfterEdit(string relativeFile, Func<string, string> edit)
    {
        var src = RepoData();
        var dir = Directory.CreateTempSubdirectory().FullName;
        foreach (var f in Directory.EnumerateFiles(src, "*.json", SearchOption.AllDirectories))
        {
            var dest = Path.Combine(dir, Path.GetRelativePath(src, f));
            Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
            File.Copy(f, dest);
        }
        var target = Path.Combine(dir, relativeFile);
        var before = File.ReadAllText(target);
        var after = edit(before);
        Assert.NotEqual(before, after);
        File.WriteAllText(target, after);
        return Assert.Throws<ContentException>(() => ContentRegistry.Load(dir)).Errors;
    }

    [Fact]
    public void StageWithoutSilhouetteChangeIsRejected() =>
        Assert.Contains(ErrorsAfterEdit("companions/dragon_01.json",
                s => s.Replace("\"silhouetteChange\": true,", "")),
            m => m.Contains("silhouetteChange"));

    [Fact]
    public void StageThatOnlyAddsNumbersIsRejected() =>
        Assert.Contains(ErrorsAfterEdit("companions/dragon_01.json",
                s => s.Replace("\"gameplayChange\": true", "\"gameplayChange\": false")),
            m => m.Contains("changeChecklist must confirm"));

    [Fact]
    public void PassiveAboveCapIsRejected() =>
        Assert.Contains(ErrorsAfterEdit("companions/dragon_01.json",
                s => s.Replace("\"statPctPerRank\": 3, \"upgradeMaterials\": [\"volcanic_shard\"] },\n    { \"key\": \"b\"",
                               "\"statPctPerRank\": 4, \"upgradeMaterials\": [\"volcanic_shard\"] },\n    { \"key\": \"b\"")),
            m => m.Contains("per-passive cap"));

    [Fact]
    public void BrokenWorldReferencesAreRejected()
    {
        Assert.Contains(ErrorsAfterEdit("zones/zone_volcanic_01.json", s => s.Replace("\"ember_imp\"", "\"missing_monster\"")),
            m => m.Contains("unknown monster 'missing_monster'"));
        Assert.Contains(ErrorsAfterEdit("dungeons/caldera_depths.json", s => s.Replace("boss_ember_guardian", "missing_boss")),
            m => m.Contains("unknown boss 'missing_boss'"));
        Assert.Contains(ErrorsAfterEdit("companions/dragon_01.json", s => s.Replace("\"trial_lava_vent\"", "\"story_ash_road\"")),
            m => m.Contains("is not a trial quest"));
    }

    [Fact]
    public void BrokenDataIsRejected()
    {
        var dir = Directory.CreateTempSubdirectory().FullName;
        Directory.CreateDirectory(Path.Combine(dir, "races"));
        File.WriteAllText(Path.Combine(dir, "races", "x.json"),
            """{"id":"x","namePlaceholder":"Final Name","baseStats":{"power":1,"agility":1,"intellect":1,"vitality":1,"spirit":1},"trainingClassId":"missing","extra":1}""");
        var e = Assert.Throws<ContentException>(() => ContentRegistry.Load(dir));
        Assert.Contains(e.Errors, m => m.Contains("extra"));
    }

    [Fact]
    public void MissingReferenceAndNonPlaceholderNameAreRejected()
    {
        var dir = Directory.CreateTempSubdirectory().FullName;
        Directory.CreateDirectory(Path.Combine(dir, "races"));
        File.WriteAllText(Path.Combine(dir, "races", "x.json"),
            """{"id":"x","namePlaceholder":"Final Name","baseStats":{"power":1,"agility":1,"intellect":1,"vitality":1,"spirit":1},"trainingClassId":"missing"}""");
        var e = Assert.Throws<ContentException>(() => ContentRegistry.Load(dir));
        Assert.Contains(e.Errors, m => m.Contains("not a Trainee class"));
        Assert.Contains(e.Errors, m => m.Contains("PLACEHOLDER_"));
    }

    [Fact]
    public void ClassWithoutPassiveIsRejected()
    {
        var errors = ErrorsAfterEdit("passives/race_a_sage_zeal.json", s => s.Replace("race_a_sage", "race_a_doctor"));
        Assert.Contains(errors, m => m.Contains("class 'race_a_sage': needs exactly one passive, has 0"));
        Assert.Contains(errors, m => m.Contains("class 'race_a_doctor': needs exactly one passive, has 2"));
    }

    [Fact]
    public void SkillBelowItsTierLevelIsRejected() =>
        Assert.Contains(ErrorsAfterEdit("skills/race_a_sage_holy_nova.json", s => s.Replace("\"unlockLevel\": 80", "\"unlockLevel\": 30")),
            m => m.Contains("below its class tier's level 60"));

    [Fact]
    public void CompanionSpecializationWithTwoSubsIsRejected() =>
        Assert.Contains(ErrorsAfterEdit("classes/race_a_knight.json", s => s.Replace("race_a_guardian", "race_a_warden")),
            m => m.Contains("class 'race_a_warden': needs 1 sub-specializations, has 2"));
}
