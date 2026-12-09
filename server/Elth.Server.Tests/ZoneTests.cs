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

    // Task 27: skills and monsters.

    static string DataDir()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null; d = d.Parent)
            if (Directory.Exists(Path.Combine(d.FullName, "data", "races"))) return Path.Combine(d.FullName, "data");
        throw new DirectoryNotFoundException("data");
    }

    sealed class TankySource : ICharacterSource
    {
        public Task<SpawnInfo?> LoadForAccount(long a) => Task.FromResult<SpawnInfo?>(new(a, 0, 0, 0, 1000, 1000));
    }

    static (ZoneServer Zone, TestClient Client, uint PlayerId) StartCombat(out uint monsterId, float monsterX = 2)
    {
        var zone = new ZoneServer(new TokenService(Key), new TankySource(),
            Elth.Shared.Definitions.ContentRegistry.Load(DataDir()), new Random(1));
        zone.Start(0);
        monsterId = zone.SpawnMonster("ember_imp", monsterX, 0);
        var c = new TestClient(zone.Port);
        RunUntil(zone, c, () => c.Server is not null);
        c.Send(new Handshake(Protocol.Version, new TokenService(Key).Issue(7).Token));
        RunUntil(zone, c, () => c.Received.OfType<HandshakeResult>().Any());
        return (zone, c, c.Received.OfType<HandshakeResult>().Single().PlayerEntityId);
    }

    [Fact]
    public void ScriptedPlayerKillsMonsterWithServerComputedDamage()
    {
        var (zone, c, me) = StartCombat(out var imp);
        using var _z = zone; using var _c = c;
        RunUntil(zone, c, () => c.Received.OfType<EntitySnapshot>().Any(s => s.Entities.Any(e => e.Id == imp)));
        Assert.Equal(EntityKind.Monster, c.Received.OfType<EntitySnapshot>().Last().Entities.Single(e => e.Id == imp).Kind);
        Assert.Equal(EntityKind.Player, c.Received.OfType<EntitySnapshot>().Last().Entities.Single(e => e.Id == me).Kind);
        Assert.Contains(c.Received.OfType<MonsterInfo>(), i => i.EntityId == imp && i.Level > 0 && i.Name.Length > 0);   // target frame data
        var maxHp = c.Received.OfType<EntitySnapshot>().Last().Entities.Single(e => e.Id == imp).MaxHp;

        uint seq = 0;
        RunUntil(zone, [c], () =>
        {
            c.Send(new SkillIntent(++seq, "race_a_trainee_strike", imp));
            return c.Received.OfType<DamageEvent>().Where(d => d.SourceId == me && d.TargetId == imp).Sum(d => d.Amount) >= maxHp;
        }, maxMs: 30000);

        var hits = c.Received.OfType<DamageEvent>().Where(d => d.SourceId == me).ToList();
        Assert.All(hits, h => Assert.InRange(h.Amount, 1, 50));                            // computed by Combat.Damage, not by the client
        Assert.True(hits.Zip(hits.Skip(1)).All(p => p.Second.Tick - p.First.Tick >= 20)); // 1 s global cooldown at 20 Hz
        Assert.Contains(c.Received.OfType<SkillRejected>(), r => r.Reason == "on cooldown");
        Assert.Contains(c.Received.OfType<DamageEvent>(), d => d.SourceId == imp && d.TargetId == me); // the monster fought back
        RunUntil(zone, c, () => c.Received.OfType<EntitySnapshot>().Last().Entities.All(e => e.Id != imp)); // dead monsters leave snapshots
    }

    [Fact]
    public void MeleeSkillsNeedToStandNextToTheTarget()
    {
        var (zone, c, _) = StartCombat(out var imp, monsterX: 5);
        using var _z = zone; using var _c = c;
        c.Send(new SkillIntent(1, "race_a_trainee_strike", imp));
        RunUntil(zone, c, () => c.Received.OfType<SkillRejected>().Any());
        Assert.Equal("out of range", c.Received.OfType<SkillRejected>().Single().Reason);
    }

    [Fact]
    public void InvalidSkillIntentsAreRejected()
    {
        var (zone, c, _) = StartCombat(out var imp, monsterX: 100);
        using var _z = zone; using var _c = c;
        c.Send(new SkillIntent(1, "race_a_trainee_strike", imp));
        c.Send(new SkillIntent(2, "race_b_trainee_race_b_trainee_strike", imp));
        c.Send(new SkillIntent(3, "race_a_trainee_strike", 9999));
        RunUntil(zone, c, () => c.Received.OfType<SkillRejected>().Count() >= 3);
        var reasons = c.Received.OfType<SkillRejected>().OrderBy(r => r.Seq).Select(r => r.Reason).ToArray();
        Assert.Equal(["out of range", "skill not available", "invalid target"], reasons);
        Assert.Empty(c.Received.OfType<DamageEvent>());
    }

    // Task 28: XP, JP, level, Skill Points.

    sealed class RecordingSource(SpawnInfo template) : ICharacterSource
    {
        public readonly List<(Elth.Shared.Formulas.CharacterProgress Progress, Dictionary<string, int> Skills)> Saves = [];
        public Task<SpawnInfo?> LoadForAccount(long a) => Task.FromResult<SpawnInfo?>(template with { CharacterId = a });
        public Task SaveProgress(long id, Elth.Shared.Formulas.CharacterProgress p, IReadOnlyDictionary<string, int> s)
        {
            lock (Saves) Saves.Add((p, new(s)));
            return Task.CompletedTask;
        }
    }

    static (ZoneServer, TestClient) StartWith(ICharacterSource source)
    {
        var zone = new ZoneServer(new TokenService(Key), source, Elth.Shared.Definitions.ContentRegistry.Load(DataDir()), new Random(1));
        zone.Start(0);
        var c = new TestClient(zone.Port);
        RunUntil(zone, c, () => c.Server is not null);
        c.Send(new Handshake(Protocol.Version, new TokenService(Key).Issue(7).Token));
        RunUntil(zone, c, () => c.Received.OfType<ProgressUpdate>().Any());
        return (zone, c);
    }

    [Fact]
    public void KillGrantsXpAndJpByRankAndLevelUpGrantsSkillPoints()
    {
        // 199 of the 200 XP Level 1 needs: one kill levels the character up.
        var source = new RecordingSource(new SpawnInfo(0, 0, 0, 0, 1000, 1000, Xp: 199));
        var (zone, c) = StartWith(source);
        using var _z = zone; using var _c = c;
        Assert.Equal(new ProgressUpdate(1, 199, 0, 0), c.Received.OfType<ProgressUpdate>().First());
        // Task 29: the hotbar list at spawn holds the Level 1 Trainee skills, fillers first (burst unlocks at Level 6).
        Assert.Equal(["race_a_trainee_strike", "race_a_trainee_guard"], c.Received.OfType<SkillRankUpdate>().Select(u => u.SkillId));
        var imp = zone.SpawnMonster("ember_imp", 3, 0);

        uint seq = 0;
        RunUntil(zone, [c], () => { c.Send(new SkillIntent(++seq, "race_a_trainee_strike", imp)); return c.Received.OfType<ProgressUpdate>().Count() >= 2; },
            maxMs: 30000);

        // ember_imp: Level 12, normal rank. XP 10 + 5 x 12 = 70, JP 1 + 12 / 20 = 1 (MonsterRanks starter values).
        var expected = Elth.Shared.Formulas.CharacterProgress.New with { Xp = 199 };
        expected = expected.AddXp(Elth.Shared.Formulas.MonsterRanks.XpForKill(12, Elth.Shared.Definitions.MonsterRank.Normal))
                           .AddJp(Elth.Shared.Formulas.MonsterRanks.JpForKill(12, Elth.Shared.Definitions.MonsterRank.Normal));
        var after = c.Received.OfType<ProgressUpdate>().Last();
        Assert.Equal(new ProgressUpdate(2, expected.Xp, 1, 2), after);
        zone.PendingSaves.Wait();
        Assert.Equal(expected, source.Saves.Last().Progress);
    }

    [Fact]
    public void DeathCostsXpThenRespawnsWithFullHpAtTheRespawnPoint()
    {
        // D21: 10 HP dies to one ember_imp hit; Level 2 with 5 XP is below the 5% loss, so it drops to Level 1.
        var source = new RecordingSource(new SpawnInfo(0, 4, 0, 0, 10, 10, Level: 2, Xp: 5, UnspentSkillPoints: 2));
        var (zone, c) = StartWith(source);
        using var _z = zone; using var _c = c;
        var imp = zone.SpawnMonster("ember_imp", 5, 0);
        var me = c.Received.OfType<HandshakeResult>().Single().PlayerEntityId;
        c.Send(new SkillIntent(1, "race_a_trainee_strike", imp));   // pull it; one hit cannot kill a Level 12 monster

        RunUntil(zone, c, () => c.Received.OfType<ProgressUpdate>().Count() >= 2, maxMs: 30000);
        var died = c.Received.OfType<ProgressUpdate>().Last();
        var expected = new Elth.Shared.Formulas.CharacterProgress(2, 5, 0, 2).ApplyDeathPenalty();
        Assert.Equal(new ProgressUpdate(1, expected.Xp, 0, 2), died);   // Skill Points are kept

        EntityState Self() => c.Received.OfType<EntitySnapshot>().Last().Entities.Single(e => e.Id == me);

        // Dead: movement is acknowledged but ignored.
        for (uint seq = 1; seq <= 5; seq++) c.Send(new MoveInput(seq, 1, 0));
        RunUntil(zone, c, () => c.Received.OfType<EntitySnapshot>().Last().LastProcessedInputSeq == 5);
        Assert.Equal((0, 4f), (Self().Hp, Self().X));

        // Back after the respawn delay at the respawn point (the origin for now) with full HP.
        RunUntil(zone, c, () => Self().Hp == 10, maxMs: 30000);
        Assert.Equal(0f, Self().X);
        zone.PendingSaves.Wait();
        Assert.Equal(expected, source.Saves.Last().Progress);
    }

    [Fact]
    public void NewLevel1CharacterBeatsALevel1StartingCityMonster()
    {
        var source = new RecordingSource(new SpawnInfo(0, 0, 0, 0, 100, 100));
        var (zone, c) = StartWith(source);
        using var _z = zone; using var _c = c;
        var critter = zone.SpawnMonster("start_critter_l1", 3, 0);

        uint seq = 0;
        RunUntil(zone, [c], () => { c.Send(new SkillIntent(++seq, "race_a_trainee_strike", critter)); return c.Received.OfType<ProgressUpdate>().Count() >= 2; },
            maxMs: 60000);

        Assert.True(c.Received.OfType<ProgressUpdate>().Last().Xp > 0);   // the kill paid XP, not a death penalty
        Assert.Contains(c.Received.OfType<DamageEvent>(), d => d.SourceId == critter);   // it fought back
    }

    [Fact]
    public void AggressiveMonstersAttackNearbyPlayersPassiveOnesWaitToBeHit()
    {
        var (zone, c) = StartWith(new RecordingSource(new SpawnInfo(0, 0, 0, 0, 1000, 1000)));
        using var _z = zone; using var _c = c;
        var passive = zone.SpawnMonster("start_critter_l1", 3, 0);
        var aggressive = zone.SpawnMonster("start_critter_l5", -5, 0);
        var far = zone.SpawnMonster("start_critter_l5", 0, 20);   // outside the aggro range

        RunUntil(zone, c, () => c.Received.OfType<DamageEvent>().Any(d => d.SourceId == aggressive), maxMs: 10000);
        for (var i = 0; i < 60; i++) zone.Tick();   // 3 s more: enough for any monster to swing
        c.Net.PollEvents();
        Assert.DoesNotContain(c.Received.OfType<DamageEvent>(), d => d.SourceId == passive || d.SourceId == far);
    }

    [Fact]
    public void SpendingSkillPointsRaisesRanksWithinTheLevelGate()
    {
        var source = new RecordingSource(new SpawnInfo(0, 0, 0, 0, 100, 100, UnspentSkillPoints: 5));
        var (zone, c) = StartWith(source);
        using var _z = zone; using var _c = c;

        for (uint i = 1; i <= 3; i++) c.Send(new SpendSkillPoint(i, "race_a_trainee_strike"));
        c.Send(new SpendSkillPoint(4, "race_c_trainee_race_c_trainee_strike"));
        RunUntil(zone, c, () => c.Received.OfType<SkillRejected>().Count() >= 2);

        Assert.Equal([1, 2, 3], c.Received.OfType<SkillRankUpdate>().Where(u => u.SkillId == "race_a_trainee_strike").Select(u => u.SkillLevel)); // spawn list, then 2 raises; Level 1 caps ranks at 3
        Assert.Equal(["rank locked until a higher character level", "skill not available"],
            c.Received.OfType<SkillRejected>().OrderBy(r => r.Seq).Select(r => r.Reason));
        Assert.Equal(3, c.Received.OfType<ProgressUpdate>().Last().UnspentSkillPoints);           // ranks 2 and 3 cost 1 each
        zone.PendingSaves.Wait();
        Assert.Equal(3, source.Saves.Last().Skills["race_a_trainee_strike"]);
    }
}
