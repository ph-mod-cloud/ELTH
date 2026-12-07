using Elth.Shared.Definitions;

// Usage: dotnet run --project tools/Elth.DataValidator [dataDir]   (default: ./data)
var dataDir = args.Length > 0 ? args[0] : "data";
try
{
    var reg = ContentRegistry.Load(dataDir);
    Console.WriteLine($"OK: {reg.Races.Count} races, {reg.Classes.Count} classes, {reg.Skills.Count} skills, {reg.ClassPassives.Count} class passives, {reg.Species.Count} species, {reg.Items.Count} items, {reg.Monsters.Count} monsters, {reg.Zones.Count} zones, {reg.Dungeons.Count} dungeons, {reg.Bosses.Count} bosses, {reg.Quests.Count} quests");
    return 0;
}
catch (ContentException e)
{
    foreach (var err in e.Errors) Console.Error.WriteLine($"ERROR {err}");
    return 1;
}
