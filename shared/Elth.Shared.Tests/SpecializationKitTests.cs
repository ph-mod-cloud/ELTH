using Elth.Shared.Definitions;
using Elth.Shared.Formulas;

public class SpecializationKitTests
{
    static readonly ContentRegistry Reg = ContentRegistry.Load(ContentTests.RepoData());

    static IEnumerable<SkillDef> SkillsOf(string classId) => Reg.Skills.Values.Where(s => s.OwnerRef == classId);

    [Fact]
    public void EachSpecializationHasItsOwnKitOnTheApprovedCadence()
    {
        var specs = Reg.Classes.Values.Where(c => c.Tier == ClassTier.Specialization).ToList();
        Assert.Equal(3, specs.Count);                                       // D2: 3 per race
        foreach (var spec in specs)
        {
            var levels = SkillsOf(spec.Id).Select(s => s.UnlockLevel).Order();
            Assert.Equal([10, 10, 10, 20, 20, 40, 40], levels);
            Assert.Contains(SkillsOf(spec.Id), s => s.Job == SkillJob.Signature);
            Assert.Equal(2, Reg.Classes.Values.Count(c => c.ParentClassId == spec.Id)); // D3: 2 sub-specializations
        }
    }

    [Fact]
    public void SubSpecializationsGetANewSkillEvery20Levels()
    {
        foreach (var sub in Reg.Classes.Values.Where(c => c.Tier == ClassTier.SubSpecialization))
        {
            Assert.Equal([60, 60, 80, 100, 120, 140], SkillsOf(sub.Id).Select(s => s.UnlockLevel).Order());
            var sovereign = Assert.Single(Reg.Classes.Values, c => c.ParentClassId == sub.Id);
            Assert.Equal(ClassTier.Sovereign, sovereign.Tier);
            Assert.Equal(sub.Roles, sovereign.Roles);                         // Sovereign never adds a role
            Assert.Contains(SkillsOf(sovereign.Id), s => s.Job == SkillJob.Capstone && s.UnlockLevel == 150);
        }
    }

    [Fact]
    public void SubSpecializationsCoverAllSixRoles() =>
        Assert.Equal(Enum.GetValues<Role>().Order(),
            Reg.Classes.Values.Where(c => c.Tier == ClassTier.SubSpecialization).SelectMany(c => c.Roles).Order());

    [Fact]
    public void KitsDoNotRepeatSkillNames() =>
        Assert.Equal(Reg.Skills.Count, Reg.Skills.Values.Select(s => s.NamePlaceholder).Distinct().Count());

    [Fact]
    public void PassiveRanks()
    {
        Assert.Equal(4, Enumerable.Range(1, 5).Sum(ClassPassives.RankCost));
        Assert.Null(ClassPassives.WhyCannotRaise(1, 1));
        Assert.Equal("not enough Skill Points", ClassPassives.WhyCannotRaise(0, 1));
        Assert.Equal("passive is at max rank", ClassPassives.WhyCannotRaise(9, 5));
        Assert.Equal(60, ClassPassives.UnlockLevel(ClassTier.SubSpecialization));
    }
}
