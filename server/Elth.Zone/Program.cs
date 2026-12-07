using Elth.Zone;

// Usage: ELTH_SIGNING_KEY=<same key as Elth.Auth> dotnet run --project server/Elth.Zone [port]
var key = Environment.GetEnvironmentVariable("ELTH_SIGNING_KEY")
          ?? (Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") == "Production"
              ? throw new InvalidOperationException("ELTH_SIGNING_KEY is required in Production")
              : "DEV-ONLY-local-signing-key-change-in-production-0123456789"); // matches Elth.Auth appsettings.Development.json
var port = args.Length > 0 ? int.Parse(args[0]) : 7777;

using var zone = new ZoneServer(new TokenService(key), new DevCharacterSource());
zone.Start(port);
Console.WriteLine($"Zone listening on UDP {zone.Port}, {ZoneServer.TickRate} Hz");
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
try { await zone.RunAsync(cts.Token); } catch (OperationCanceledException) { }
