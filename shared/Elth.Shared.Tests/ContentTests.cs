using Elth.Shared.Definitions;

public class ContentTests
{
    static string RepoData()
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
        Assert.All(reg.Skills.Values, s => Assert.True(reg.Classes.ContainsKey(s.OwnerRef)));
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
}
