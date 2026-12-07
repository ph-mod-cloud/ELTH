using Elth.Shared.Net;
using Elth.Zone;
using LiteNetLib;

public class ZoneTests
{
    const string Key = "test-signing-key-at-least-32-bytes-long!!";

    sealed class TestClient : IDisposable
    {
        public readonly List<IServerMessage> Received = [];
        public readonly NetManager Net;
        public NetPeer? Server;

        public TestClient(int port)
        {
            var l = new EventBasedNetListener();
            l.NetworkReceiveEvent += (_, r, _, _) => { Received.Add(Protocol.ReadServer(r.GetRemainingBytes())); r.Recycle(); };
            l.PeerConnectedEvent += p => Server = p;
            l.PeerDisconnectedEvent += (_, info) =>
            {
                if (info.AdditionalData.AvailableBytes > 0) Received.Add(Protocol.ReadServer(info.AdditionalData.GetRemainingBytes()));
            };
            Net = new NetManager(l);
            Net.Start();
            Net.Connect("127.0.0.1", port, ZoneServer.ConnectionKey);
        }

        public void Send(IClientMessage m) => Server!.Send(Protocol.Write(m), DeliveryMethod.ReliableOrdered);
        public void Dispose() => Net.Stop();
    }

    static void RunUntil(ZoneServer zone, TestClient c, Func<bool> done, int maxMs = 5000) => RunUntil(zone, [c], done, maxMs);

    static void RunUntil(ZoneServer zone, TestClient[] clients, Func<bool> done, int maxMs = 5000)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (!done())
        {
            if (sw.ElapsedMilliseconds > maxMs) throw new TimeoutException();
            zone.Tick();
            foreach (var c in clients) c.Net.PollEvents();
            Thread.Sleep(5);
        }
    }

    /// <summary>Account 1000 spawns far away from everyone else.</summary>
    sealed class SpreadSource : ICharacterSource
    {
        public Task<SpawnInfo?> LoadForAccount(long a) =>
            Task.FromResult<SpawnInfo?>(a == 1000 ? new(a, 1000, 0, 1000, 100, 100) : new(a, 0, 0, 0, 100, 100));
    }

    static ZoneServer StartZone()
    {
        var zone = new ZoneServer(new TokenService(Key), new SpreadSource());
        zone.Start(0);
        return zone;
    }

    [Fact]
    public void ClientConnectsSpawnsAndReceivesSnapshots()
    {
        using var zone = StartZone();
        using var c = new TestClient(zone.Port);
        RunUntil(zone, c, () => c.Server is not null);
        c.Send(new Handshake(Protocol.Version, new TokenService(Key).Issue(42).Token));
        RunUntil(zone, c, () => c.Received.OfType<EntitySnapshot>().Count() >= 3);

        var result = Assert.Single(c.Received.OfType<HandshakeResult>());
        Assert.True(result.Accepted);
        var snap = c.Received.OfType<EntitySnapshot>().Last();
        Assert.Contains(snap.Entities, e => e.Id == result.PlayerEntityId && e.Hp == 100);
        Assert.Equal(1, zone.PlayerCount);
    }

    [Fact]
    public void ServerMovesPlayerFromIntentAtFixedSpeed()
    {
        using var zone = StartZone();
        using var c = new TestClient(zone.Port);
        RunUntil(zone, c, () => c.Server is not null);
        c.Send(new Handshake(Protocol.Version, new TokenService(Key).Issue(7).Token));
        RunUntil(zone, c, () => c.Received.OfType<HandshakeResult>().Any());
        var id = c.Received.OfType<HandshakeResult>().Single().PlayerEntityId;

        c.Send(new MoveInput(1, 1, 0));
        RunUntil(zone, c, () => c.Received.OfType<EntitySnapshot>().Any(s => s.LastProcessedInputSeq == 1));
        var first = c.Received.OfType<EntitySnapshot>().First(s => s.LastProcessedInputSeq == 1);
        var x = first.Entities.Single(e => e.Id == id).X;
        Assert.InRange(x, 0.01f, ZoneServer.MoveSpeed * ZoneServer.TickSeconds * 1.001f);
    }

    [Fact]
    public void InvalidTokenIsRejected()
    {
        using var zone = StartZone();
        using var c = new TestClient(zone.Port);
        RunUntil(zone, c, () => c.Server is not null);
        c.Send(new Handshake(Protocol.Version, new TokenService(Key + "-forged").Issue(1).Token));
        RunUntil(zone, c, () => c.Received.OfType<HandshakeResult>().Any());
        Assert.Equal(new HandshakeResult(false, 0, "invalid token"), c.Received.OfType<HandshakeResult>().Single());
        Assert.Equal(0, zone.PlayerCount);
    }

    [Fact]
    public void InputBeforeHandshakeDisconnects()
    {
        using var zone = StartZone();
        using var c = new TestClient(zone.Port);
        RunUntil(zone, c, () => c.Server is not null);
        c.Send(new MoveInput(1, 1, 0));
        RunUntil(zone, c, () => c.Server!.ConnectionState != ConnectionState.Connected);
        Assert.Equal(0, zone.PlayerCount);
    }

    static uint Join(ZoneServer zone, TestClient c, long account) => Join(zone, [c], c, account);

    static uint Join(ZoneServer zone, TestClient[] all, TestClient c, long account)
    {
        RunUntil(zone, all, () => c.Server is not null);
        c.Send(new Handshake(Protocol.Version, new TokenService(Key).Issue(account).Token));
        RunUntil(zone, all, () => c.Received.OfType<HandshakeResult>().Any());
        return c.Received.OfType<HandshakeResult>().Single().PlayerEntityId;
    }

    [Fact]
    public void SpeedHackIsCorrectedAndLogged()
    {
        using var zone = StartZone();
        var anomalies = new List<(long, string)>();
        zone.Anomaly += (id, kind) => anomalies.Add((id, kind));
        using var c = new TestClient(zone.Port);
        var id = Join(zone, c, 5);

        c.Send(new MoveInput(1, 30, 40));    // length 50: fifty times max speed
        RunUntil(zone, c, () => c.Received.OfType<EntitySnapshot>().Any(s => s.LastProcessedInputSeq == 1));
        var me = c.Received.OfType<EntitySnapshot>().First(s => s.LastProcessedInputSeq == 1).Entities.Single(e => e.Id == id);
        var dist = MathF.Sqrt(me.X * me.X + me.Z * me.Z);
        Assert.InRange(dist, 0.01f, ZoneServer.MoveSpeed * ZoneServer.TickSeconds * 1.001f);
        Assert.Contains((5L, "speed hack: move direction longer than 1"), anomalies);
    }

    [Fact]
    public void PlayersOnlySeeNearbyEntities()
    {
        using var zone = StartZone();
        using var near1 = new TestClient(zone.Port);
        using var near2 = new TestClient(zone.Port);
        using var far = new TestClient(zone.Port);
        TestClient[] all = [near1, near2, far];
        var a = Join(zone, all, near1, 1);
        var b = Join(zone, all, near2, 2);
        var f = Join(zone, all, far, 1000);
        foreach (var c in all) c.Received.Clear();
        RunUntil(zone, all, () => all.All(c => c.Received.OfType<EntitySnapshot>().Any()));

        var seenByNear = near1.Received.OfType<EntitySnapshot>().Last().Entities.Select(e => e.Id).ToHashSet();
        var seenByFar = far.Received.OfType<EntitySnapshot>().Last().Entities.Select(e => e.Id).ToHashSet();
        Assert.Equal([a, b], seenByNear.Order());
        Assert.Equal([f], seenByFar);
    }
}
