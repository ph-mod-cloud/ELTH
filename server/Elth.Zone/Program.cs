using Elth.Persistence;
using Elth.Zone;
using Npgsql;

// Usage: ELTH_SIGNING_KEY=<same key as Elth.Auth> dotnet run --project server/Elth.Zone [port]
var key = Environment.GetEnvironmentVariable("ELTH_SIGNING_KEY")
          ?? (Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") == "Production"
              ? throw new InvalidOperationException("ELTH_SIGNING_KEY is required in Production")
              : "DEV-ONLY-local-signing-key-change-in-production-0123456789"); // matches Elth.Auth appsettings.Development.json
var port = args.Length > 0 ? int.Parse(args[0]) : 7777;

// Characters come from PostgreSQL when ConnectionStrings__Elth or ELTH_DB is set; otherwise everyone spawns at the origin.
var zoneId = Environment.GetEnvironmentVariable("ELTH_ZONE_ID") ?? "zone_volcanic_01";
var dbConnection = Environment.GetEnvironmentVariable("ConnectionStrings__Elth") ?? Environment.GetEnvironmentVariable("ELTH_DB");
await using var db = string.IsNullOrEmpty(dbConnection) ? null : NpgsqlDataSource.Create(dbConnection);
ICharacterSource characters = db is null
    ? new DevCharacterSource()
    : new DbCharacterSource(new CharacterRepository(db), zoneId);

using var zone = new ZoneServer(new TokenService(key), characters);
zone.Anomaly += (characterId, kind) => Console.WriteLine($"ANOMALY character={characterId} {kind}"); // shortcut: console until audit_event writes are wired
zone.Start(port);
Console.WriteLine($"Zone {zoneId} listening on UDP {zone.Port}, {ZoneServer.TickRate} Hz, characters from {(db is null ? "dev source" : "PostgreSQL")}");
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
try { await zone.RunAsync(cts.Token); } catch (OperationCanceledException) { }
