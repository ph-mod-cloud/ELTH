using Elth.Shared.Definitions;

// Usage: dotnet run --project tools/Elth.DataValidator [dataDir]   (default: ./data)
var dataDir = args.Length > 0 ? args[0] : "data";
try
{
    var reg = ContentRegistry.Load(dataDir);
    Console.WriteLine($"OK: {reg.Races.Count} races, {reg.Classes.Count} classes, {reg.Skills.Count} skills");
    return 0;
}
catch (ContentException e)
{
    foreach (var err in e.Errors) Console.Error.WriteLine($"ERROR {err}");
    return 1;
}
