using System.Diagnostics;
using System.Net.Http.Json;
using Elth.Shared.Net;
using LiteNetLib;

// Usage: dotnet run --project tools/Elth.LoadBot -- [bots=20] [minutes=10] [auth=http://localhost:5000] [zone=127.0.0.1:7777]
// Run Elth.Auth with a higher limit for load tests: --Auth:RateLimitPerMinute=1000 (default 10 per IP).
// Each bot registers (or reuses) a test account, logs in, joins the zone and walks in random directions at 20 Hz.
var bots = args.Length > 0 ? int.Parse(args[0]) : 20;
var minutes = args.Length > 1 ? double.Parse(args[1]) : 10;
var auth = new Uri(args.Length > 2 ? args[2] : "http://localhost:5000");
var zone = (args.Length > 3 ? args[3] : "127.0.0.1:7777").Split(':');
var (zoneHost, zonePort) = (zone[0], int.Parse(zone[1]));

using var http = new HttpClient { BaseAddress = auth };
var list = new List<Bot>();
for (var i = 0; i < bots; i++)
{
    var creds = new { email = $"loadbot{i}@elth.test", password = "loadbot-password-123" };
    await http.PostAsJsonAsync("/register", creds); // 409 when the account exists is fine
    var login = await http.PostAsJsonAsync("/login", creds);
    if (!login.IsSuccessStatusCode) { Console.Error.WriteLine($"bot {i}: login failed {(int)login.StatusCode}"); return 1; }
    var token = (await login.Content.ReadFromJsonAsync<LoginResponse>())!.Token;
    list.Add(new Bot(i, token, zoneHost, zonePort));
}

var sw = Stopwatch.StartNew();
var nextReport = 10.0;
while (sw.Elapsed.TotalMinutes < minutes)
{
    foreach (var b in list) b.Step();
    if (sw.Elapsed.TotalSeconds >= nextReport) { Report(list, sw.Elapsed); nextReport += 10; }
    Thread.Sleep(50);
}
Report(list, sw.Elapsed);
foreach (var b in list) b.Stop();
return list.All(b => b.Joined && b.Snapshots > 0) ? 0 : 1;

static void Report(List<Bot> bots, TimeSpan t)
{
    var joined = bots.Where(b => b.Joined).ToList();
    var pings = joined.Select(b => b.PingMs).Order().ToList();
    var p95 = pings.Count == 0 ? 0 : pings[(int)Math.Ceiling(pings.Count * 0.95) - 1];
    Console.WriteLine($"{t:mm\\:ss} joined {joined.Count}/{bots.Count}  " +
                      $"RTT avg {(pings.Count == 0 ? 0 : pings.Average()):F0} ms p95 {p95} ms  " +
                      $"snapshots/s per bot {(joined.Count == 0 ? 0 : joined.Average(b => b.Snapshots) / t.TotalSeconds):F1}  " +
                      $"disconnects {bots.Sum(b => b.Disconnects)}");
}

sealed class Bot
{
    readonly NetManager net;
    readonly string token;
    readonly Random rng;
    NetPeer? server;
    uint seq;
    float dirX, dirZ;
    public bool Joined;
    public long Snapshots;
    public int Disconnects;
    public int PingMs => server?.Ping ?? 0;

    public Bot(int id, string token, string host, int port)
    {
        this.token = token;
        rng = new Random(id);
        var l = new EventBasedNetListener();
        l.PeerConnectedEvent += p => { server = p; Send(new Handshake(Protocol.Version, token)); };
        l.PeerDisconnectedEvent += (_, _) => { Joined = false; server = null; Disconnects++; };
        l.NetworkReceiveEvent += (_, r, _, _) =>
        {
            switch (Protocol.ReadServer(r.GetRemainingBytes()))
            {
                case HandshakeResult { Accepted: true }: Joined = true; break;
                case HandshakeResult h: Console.Error.WriteLine($"rejected: {h.Reason}"); break;
                case EntitySnapshot: Snapshots++; break;
            }
            r.Recycle();
        };
        net = new NetManager(l);
        net.Start();
        net.Connect(host, port, "elth");
    }

    public void Step()
    {
        net.PollEvents();
        if (!Joined) return;
        if (seq % 40 == 0) // new random direction every 2 s
        {
            var a = rng.NextDouble() * Math.PI * 2;
            (dirX, dirZ) = ((float)Math.Cos(a), (float)Math.Sin(a));
        }
        Send(new MoveInput(++seq, dirX, dirZ));
    }

    void Send(IClientMessage m) => server?.Send(Protocol.Write(m), DeliveryMethod.ReliableOrdered);
    public void Stop() => net.Stop();
}

record LoginResponse(string Token, DateTime ExpiresAt);
