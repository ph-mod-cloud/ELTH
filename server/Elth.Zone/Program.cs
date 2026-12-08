using Elth.Persistence;
using Elth.Shared.Definitions;
using Elth.Zone;
using Npgsql;

// Usage: ELTH_SIGNING_KEY=<same key as Elth.Auth> dotnet run --project server/Elth.Zone [port]
var key = Environment.GetEnvironmentVariable("ELTH_SIGNING_KEY")
          ?? (Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") == "Production"
              ? throw new InvalidOperationException("ELTH_SIGNING_KEY is required in Production")
              : "DEV-ONLY-local-signing-key-change-in-production-0123456789"); // matches Elth.Auth appsettings.Development.json
var port = args.Length > 0 ? int.Parse(args[0]) : 7777;

// Characters come from PostgreSQL when ConnectionStrings__Elth or ELTH_DB is set; otherwise everyone spawns at the origin.
var zoneId = Environment.GetEnvironmentVariable("ELTH_ZONE_ID") ?? "zone_start_city";   // vertical slice: players start in the starting city (D18)
var dbConnection = Environment.GetEnvironmentVariable("ConnectionStrings__Elth") ?? Environment.GetEnvironmentVariable("ELTH_DB");
await using var db = string.IsNullOrEmpty(dbConnection) ? null : NpgsqlDataSource.Create(dbConnection);
ICharacterSource characters = db is null
    ? new DevCharacterSource()
    : new DbCharacterSource(new CharacterRepository(db), zoneId);

// Content: ELTH_DATA, or the nearest "data" folder above the working directory or the executable.
var dataDir = Environment.GetEnvironmentVariable("ELTH_DATA") ?? FindDataDir(Directory.GetCurrentDirectory()) ?? FindDataDir(AppContext.BaseDirectory)
              ?? throw new InvalidOperationException("data folder not found; set ELTH_DATA");
var content = ContentRegistry.Load(dataDir);

using var zone = new ZoneServer(new TokenService(key), characters, content);
// shortcut: zone data has no spawn points yet, so monsters stand in rings around the origin (the respawn point),
// one ring per monster level: Level 1 closest (about 18 m), each level about 8 m further out.
if (content.Zones.TryGetValue(zoneId, out var zoneDef))
    foreach (var spawn in zoneDef.MonsterSpawns)
        for (var i = 0; i < spawn.Count; i++)
        {
            var level = content.Monsters[spawn.MonsterId].Level;
            var angle = (i + 0.5f * level) * 2 * MathF.PI / spawn.Count;
            var radius = 10 + 8 * level + 3 * (i % 2);
            zone.SpawnMonster(spawn.MonsterId, radius * MathF.Cos(angle), radius * MathF.Sin(angle), spawn.RespawnSeconds);
        }
zone.Anomaly += (characterId, kind) => Console.WriteLine($"ANOMALY character={characterId} {kind}"); // shortcut: console until audit_event writes are wired
zone.Start(port);
Console.WriteLine($"Zone {zoneId} listening on UDP {zone.Port}, {ZoneServer.TickRate} Hz, characters from {(db is null ? "dev source" : "PostgreSQL")}");
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
try { await zone.RunAsync(cts.Token); } catch (OperationCanceledException) { }

static string? FindDataDir(string dir)
{
    for (var d = new DirectoryInfo(dir); d is not null; d = d.Parent)
        if (Directory.Exists(Path.Combine(d.FullName, "data", "races"))) return Path.Combine(d.FullName, "data");
    return null;
}
