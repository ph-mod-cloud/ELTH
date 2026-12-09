using Elth.Shared.Definitions;
using Elth.Shared.Formulas;
using Elth.Shared.Net;
using LiteNetLib;

namespace Elth.Zone;

public sealed record SpawnInfo(long CharacterId, float X, float Y, float Z, int Hp, int MaxHp, int Level = 1, string RaceId = "race_a",
    long Xp = 0, int Jp = 0, int UnspentSkillPoints = 0, IReadOnlyDictionary<string, int>? SkillLevels = null, int HighestLevel = 0);

/// <summary>Loads the character an account plays in this zone. Null means "no character here".</summary>
public interface ICharacterSource
{
    Task<SpawnInfo?> LoadForAccount(long accountId);

    /// <summary>Task 28: stores progression and skill ranks. Sources without storage keep nothing.</summary>
    Task SaveProgress(long characterId, CharacterProgress progress, IReadOnlyDictionary<string, int> skillLevels) => Task.CompletedTask;
}

/// <summary>shortcut: spawns every account at the origin; replace with the Elth.Persistence source once task 20 lands.</summary>
public sealed class DevCharacterSource : ICharacterSource
{
    public Task<SpawnInfo?> LoadForAccount(long accountId) => Task.FromResult<SpawnInfo?>(new(accountId, 0, 0, 0, 100, 100));
}

/// <summary>
/// Authoritative zone simulation (task 22): 20 Hz tick, JWT handshake, spawn, movement from intent, snapshots.
/// All state is touched only from <see cref="Tick"/>, so no locking is needed.
/// </summary>
public sealed class ZoneServer : IDisposable
{
    public const int TickRate = Movement.TickRate;
    public const float TickSeconds = Movement.TickSeconds;
    public const float MoveSpeed = Movement.MoveSpeed;
    public const int MaxQueuedInputs = 10;             // about half a second of input; more is dropped
    public const string ConnectionKey = "elth";
    public const float CellSize = 32f;                 // interest grid: each player sees its cell and the 8 around it
    public const int MaxInputsPerTick = 3;             // a 20 Hz client sends 1; more is flooding

    // Task 27 starter values (proposal, docs/ELTH_DESIGN.md 2.8): SkillDef has no resource fields yet.
    public const float GlobalCooldownSeconds = 1f;
    public const double CritChance = 0.05;
    public const float MonsterMeleeRange = 2f;
    public const float MonsterMoveSpeed = 4f;
    public const float MonsterLeashRange = 30f;        // a monster pulled further than this from its spawn resets
    public const float MonsterAttackSeconds = 2f;
    public const float AggroRange = 8f;                // proposal: an aggressive monster notices a living player this close
    public const float RespawnSeconds = 5f;            // D21 proposal: delay before a dead player comes back

    /// <summary>Raised for suspicious input: (characterId, kind). The host writes these to audit_event.</summary>
    public event Action<long, string>? Anomaly;

    sealed class Player(NetPeer peer, uint entityId, SpawnInfo spawn)
    {
        public NetPeer Peer { get; } = peer;
        public uint EntityId { get; } = entityId;
        public long CharacterId { get; } = spawn.CharacterId;
        public float X = spawn.X, Y = spawn.Y, Z = spawn.Z, Yaw;
        public int Hp = spawn.Hp, MaxHp = spawn.MaxHp;
        public readonly Queue<MoveInput> Inputs = new();
        public uint LastProcessedSeq;
        public int InputsThisTick;
        public CharacterProgress Progress = new(spawn.Level, spawn.Xp, spawn.Jp, spawn.UnspentSkillPoints, spawn.HighestLevel);
        public int Level => Progress.Level;
        public readonly Dictionary<string, int> SkillLevels = new(spawn.SkillLevels ?? new Dictionary<string, int>());
        public Task SaveChain = Task.CompletedTask;
        public string RaceId = spawn.RaceId;
        public uint GcdReadyTick, RespawnTick;
        public readonly Dictionary<string, uint> SkillReadyTick = [];
    }

    sealed class Monster(uint entityId, MonsterDef def, float x, float z, int respawnSeconds)
    {
        public uint EntityId { get; } = entityId;
        public MonsterDef Def { get; } = def;
        public float SpawnX { get; } = x;
        public float SpawnZ { get; } = z;
        public int RespawnSeconds { get; } = respawnSeconds;
        public int MaxHp { get; } = (int)MonsterRanks.Scale(MonsterRanks.BaseHp(def.Level), def.Rank);
        public float X = x, Z = z, Yaw;
        public int Hp;
        public Player? Target;
        public uint NextAttackTick, RespawnTick;
        public bool Alive => Hp > 0;
    }

    readonly NetManager net;
    readonly TokenService tokens;
    readonly ICharacterSource characters;
    readonly ContentRegistry? content;
    readonly Random rng;
    readonly Dictionary<uint, Monster> monsters = [];
    readonly Dictionary<int, Player> players = [];                 // by peer id
    readonly List<(NetPeer Peer, Task<(long? Account, SpawnInfo? Spawn)> Work)> pendingHandshakes = [];
    readonly HashSet<int> handshaking = [];
    uint nextEntityId = 1;

    public uint CurrentTick { get; private set; }
    public int PlayerCount => players.Count;
    public int Port => net.LocalPort;

    public ZoneServer(TokenService tokens, ICharacterSource characters, ContentRegistry? content = null, Random? rng = null)
    {
        this.tokens = tokens;
        this.characters = characters;
        this.content = content;
        this.rng = rng ?? Random.Shared;
        var listener = new EventBasedNetListener();
        listener.ConnectionRequestEvent += r => r.AcceptIfKey(ConnectionKey);
        listener.NetworkReceiveEvent += (peer, reader, _, _) =>
        {
            var bytes = reader.GetRemainingBytes();
            reader.Recycle();
            OnMessage(peer, bytes);
        };
        listener.PeerDisconnectedEvent += (peer, _) =>
        {
            if (players.Remove(peer.Id, out var gone))
                foreach (var m in monsters.Values) if (m.Target == gone) m.Target = null;
            handshaking.Remove(peer.Id);
        };
        net = new NetManager(listener) { AutoRecycle = false };
    }

    /// <summary>Places a monster from content data; it respawns at the same spot after <paramref name="respawnSeconds"/>.</summary>
    public uint SpawnMonster(string monsterId, float x, float z, int respawnSeconds = 60)
    {
        var def = content?.Monsters.GetValueOrDefault(monsterId) ?? throw new ArgumentException($"unknown monster '{monsterId}'");
        var m = new Monster(nextEntityId++, def, x, z, respawnSeconds);
        m.Hp = m.MaxHp;
        monsters[m.EntityId] = m;
        return m.EntityId;
    }

    public void Start(int port) { if (!net.Start(port)) throw new InvalidOperationException($"cannot bind UDP port {port}"); }

    public async Task RunAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(TickSeconds));
        while (await timer.WaitForNextTickAsync(ct)) Tick();
    }

    public void Tick()
    {
        net.PollEvents();
        FinishHandshakes();
        foreach (var p in players.Values) { Respawn(p); Move(p); p.InputsThisTick = 0; }
        foreach (var m in monsters.Values) MonsterAct(m);
        CurrentTick++;
        Broadcast();
    }

    void OnMessage(NetPeer peer, byte[] bytes)
    {
        IClientMessage msg;
        try { msg = Protocol.ReadClient(bytes); }
        catch (ProtocolException) { net.DisconnectPeer(peer); return; }  // malformed or forged input ends the session

        players.TryGetValue(peer.Id, out var player);
        switch (msg)
        {
            case Handshake h when player is null && handshaking.Add(peer.Id):
                if (h.ProtocolVersion != Protocol.Version) { Reject(peer, "protocol version mismatch"); return; }
                pendingHandshakes.Add((peer, Authenticate(h.Token)));
                break;
            case MoveInput m when player is not null:
                if (++player.InputsThisTick == MaxInputsPerTick + 1) Anomaly?.Invoke(player.CharacterId, "input flood");
                if (m.DirX * m.DirX + m.DirZ * m.DirZ > 1.0001f)
                    Anomaly?.Invoke(player.CharacterId, "speed hack: move direction longer than 1"); // Movement.Step clamps it
                var newest = player.Inputs.Count > 0 ? player.Inputs.Last().Seq : player.LastProcessedSeq;
                if (m.Seq > newest && player.Inputs.Count < MaxQueuedInputs) player.Inputs.Enqueue(m); // drop stale, replayed or excess
                break;
            case SkillIntent s when player is not null:
                if (WhySkillRejected(player, s) is { } reason) Send(peer, new SkillRejected(s.Seq, reason));
                break;
            case SpendSkillPoint sp when player is not null:
                if (WhySpendRejected(player, sp) is { } why) Send(peer, new SkillRejected(sp.Seq, why));
                break;
            default:
                net.DisconnectPeer(peer);   // anything before a handshake, or a second handshake
                break;
        }
    }

    async Task<(long?, SpawnInfo?)> Authenticate(string token)
    {
        var account = await tokens.Validate(token);
        return account is null ? (null, null) : (account, await characters.LoadForAccount(account.Value));
    }

    void FinishHandshakes()
    {
        for (var i = pendingHandshakes.Count - 1; i >= 0; i--)
        {
            var (peer, work) = pendingHandshakes[i];
            if (!work.IsCompleted) continue;
            pendingHandshakes.RemoveAt(i);
            handshaking.Remove(peer.Id);
            if (peer.ConnectionState != ConnectionState.Connected) continue;
            var (account, spawn) = work.IsCompletedSuccessfully ? work.Result : (null, null);
            if (account is null) { Reject(peer, "invalid token"); continue; }
            if (spawn is null) { Reject(peer, "no character in this zone"); continue; }
            var player = new Player(peer, nextEntityId++, spawn);
            players[peer.Id] = player;
            Send(peer, new HandshakeResult(true, player.EntityId, ""));
            SendProgress(player);
            SendSkills(player);
            foreach (var m in monsters.Values) Send(peer, new MonsterInfo(m.EntityId, m.Def.NamePlaceholder, m.Def.Level));
        }
    }

    /// <summary>The rejection travels as the disconnect payload, so it cannot be lost behind the disconnect.</summary>
    void Reject(NetPeer peer, string reason) => net.DisconnectPeer(peer, Protocol.Write(new HandshakeResult(false, 0, reason)));

    void Move(Player p)
    {
        // One queued input per tick, the same step the client predicts with; no input means no movement.
        if (!p.Inputs.TryDequeue(out var m)) return;
        if (p.Hp <= 0) { p.LastProcessedSeq = m.Seq; return; }   // the dead do not move; the client snaps back
        var (oldX, oldZ) = (p.X, p.Z);
        (p.X, p.Z) = Movement.Step(p.X, p.Z, m.DirX, m.DirZ);
        // Teleport check: no code path may move a player further than one tick of max speed.
        var step = MathF.Sqrt((p.X - oldX) * (p.X - oldX) + (p.Z - oldZ) * (p.Z - oldZ));
        if (step > MoveSpeed * TickSeconds * 1.01f)
        {
            Anomaly?.Invoke(p.CharacterId, "teleport: moved further than max speed allows");
            (p.X, p.Z) = (oldX, oldZ);
        }
        if (m.DirX != 0 || m.DirZ != 0) p.Yaw = MathF.Atan2(m.DirX, m.DirZ) * 180 / MathF.PI;
        p.LastProcessedSeq = m.Seq;
    }

    /// <summary>Task 27: validates a skill intent and applies server-computed damage. Returns the rejection reason, or null.</summary>
    string? WhySkillRejected(Player p, SkillIntent s)
    {
        if (content is null) return "skills are not available in this zone";
        if (p.Hp <= 0) return "dead";
        if (AvailableSkill(p, s.SkillId) is not var (race, skill)) return "skill not available";
        if (skill.Job is SkillJob.Defensive or SkillJob.Utility) return "skill effect not implemented yet";
        if (CurrentTick < p.GcdReadyTick || CurrentTick < p.SkillReadyTick.GetValueOrDefault(skill.Id)) return "on cooldown";
        if (!monsters.TryGetValue(s.TargetEntityId, out var target) || !target.Alive) return "invalid target";
        if (Distance(p.X, p.Z, target.X, target.Z) > skill.Range) return "out of range";
        // shortcut: no resource check, SkillDef has no resourceCost yet.

        p.GcdReadyTick = CurrentTick + Ticks(GlobalCooldownSeconds);
        p.SkillReadyTick[skill.Id] = CurrentTick + Ticks((float)skill.Cooldown);
        var crit = rng.NextDouble() < CritChance;
        var stat = StatValue(race.BaseStats, skill.ScalingStat);
        var amount = Math.Max(1, (int)Math.Round(Combat.Damage(skill.BasePower, stat, RankOf(p, skill.Id), p.Level,
            target.Def.Stats.Defense, 0, crit, 1.0, Mode.PvE, isCompanion: false)));
        target.Hp = Math.Max(0, target.Hp - amount);
        target.Target ??= p;
        SendNear(target.X, target.Z, new DamageEvent(CurrentTick, p.EntityId, target.EntityId, amount, crit));
        if (!target.Alive)
        {
            target.Target = null;
            target.RespawnTick = CurrentTick + Ticks(target.RespawnSeconds);
            Reward(p, target.Def);
        }
        return null;
    }

    /// <summary>
    /// Trainee kit only (shortcut: the character's class is not loaded into the zone yet). Rank 1 is free on unlock.
    /// </summary>
    (RaceDef, SkillDef)? AvailableSkill(Player p, string skillId) =>
        content is not null && content.Races.TryGetValue(p.RaceId, out var race)
        && content.Skills.TryGetValue(skillId, out var skill) && skill.OwnerType == OwnerType.Character
        && skill.OwnerRef == race.TrainingClassId && skill.UnlockLevel <= p.Level
            ? (race, skill) : null;

    static int RankOf(Player p, string skillId) => p.SkillLevels.GetValueOrDefault(skillId, 1);

    /// <summary>Task 28 and D14: the killing blow earns Character XP and JP scaled by monster rank (D15).</summary>
    // shortcut: the last hitter gets the whole reward; party and damage-share rules come with group content.
    void Reward(Player p, MonsterDef m)
    {
        var level = p.Level;
        p.Progress = p.Progress.AddXp(MonsterRanks.XpForKill(m.Level, m.Rank)).AddJp(MonsterRanks.JpForKill(m.Level, m.Rank));
        SendProgress(p);
        if (p.Level != level) SendSkills(p);   // a level-up can unlock skills
        Save(p);
    }

    /// <summary>Task 29: the skills the player can use, with ranks, so the client can fill its hotbar (fillers first).</summary>
    void SendSkills(Player p)
    {
        if (content is null) return;
        foreach (var skill in content.Skills.Values.Where(k => AvailableSkill(p, k.Id) is not null)
                     .OrderBy(k => k.Job).ThenBy(k => k.UnlockLevel).ThenBy(k => k.Id))
            Send(p.Peer, new SkillRankUpdate(skill.Id, RankOf(p, skill.Id)));
    }

    string? WhySpendRejected(Player p, SpendSkillPoint s)
    {
        if (AvailableSkill(p, s.SkillId) is not var (_, skill)) return "skill not available";
        var rank = RankOf(p, skill.Id);
        if (Skills.WhyCannotRaise(p.Level, p.Progress.UnspentSkillPoints, rank, skill.MaxSkillLevel) is { } why) return why;
        p.Progress = p.Progress with { UnspentSkillPoints = p.Progress.UnspentSkillPoints - Skills.RankCost(rank + 1) };
        p.SkillLevels[skill.Id] = rank + 1;
        Send(p.Peer, new SkillRankUpdate(skill.Id, rank + 1));
        SendProgress(p);
        Save(p);
        return null;
    }

    void SendProgress(Player p) =>
        Send(p.Peer, new ProgressUpdate(p.Progress.Level, p.Progress.Xp, p.Progress.Jp, p.Progress.UnspentSkillPoints));

    /// <summary>Saves run one after another per character, so an older save never lands after a newer one.</summary>
    void Save(Player p)
    {
        var (progress, skills) = (p.Progress, new Dictionary<string, int>(p.SkillLevels));
        p.SaveChain = p.SaveChain.ContinueWith(_ => characters.SaveProgress(p.CharacterId, progress, skills)).Unwrap();
        p.SaveChain.ContinueWith(t => Console.Error.WriteLine($"save failed for character {p.CharacterId}: {t.Exception?.GetBaseException().Message}"),
            TaskContinuationOptions.OnlyOnFaulted);
    }

    /// <summary>Tests: waits until every queued save has finished.</summary>
    public Task PendingSaves => Task.WhenAll(players.Values.Select(p => p.SaveChain));

    void MonsterAct(Monster m)
    {
        if (!m.Alive)
        {
            if (CurrentTick >= m.RespawnTick) { m.Hp = m.MaxHp; (m.X, m.Z) = (m.SpawnX, m.SpawnZ); }
            return;
        }
        if (m.Target is null && m.Def.Aggressive)
            m.Target = players.Values.Where(p => p.Hp > 0 && Distance(p.X, p.Z, m.X, m.Z) <= AggroRange)
                .MinBy(p => Distance(p.X, p.Z, m.X, m.Z));
        var t = m.Target;
        if (t is null || t.Hp <= 0 || Distance(t.X, t.Z, m.SpawnX, m.SpawnZ) > MonsterLeashRange)
        {
            // Reset: drop the target, return home and heal (shortcut: instant, no walk back).
            if (t is not null) { m.Target = null; m.Hp = m.MaxHp; (m.X, m.Z) = (m.SpawnX, m.SpawnZ); }
            return;
        }
        var d = Distance(m.X, m.Z, t.X, t.Z);
        if (d > MonsterMeleeRange)
        {
            var step = MathF.Min(MonsterMoveSpeed * TickSeconds, d - MonsterMeleeRange);
            m.X += (t.X - m.X) / d * step;
            m.Z += (t.Z - m.Z) / d * step;
            m.Yaw = MathF.Atan2(t.X - m.X, t.Z - m.Z) * 180 / MathF.PI;
            return;
        }
        if (CurrentTick < m.NextAttackTick) return;
        m.NextAttackTick = CurrentTick + Ticks(MonsterAttackSeconds);
        var amount = (int)MonsterRanks.Scale(MonsterRanks.BaseHitDamage(m.Def.Level), m.Def.Rank);
        t.Hp = Math.Max(0, t.Hp - amount);
        SendNear(t.X, t.Z, new DamageEvent(CurrentTick, m.EntityId, t.EntityId, amount, false));
        if (t.Hp == 0) Die(t);
    }

    /// <summary>D21: death costs XP (may drop a level) and removes all buffs (none exist yet). Skill ranks and SP stay.</summary>
    void Die(Player p)
    {
        p.Progress = p.Progress.ApplyDeathPenalty();
        p.RespawnTick = CurrentTick + Ticks(RespawnSeconds);
        SendProgress(p);
        Save(p);
    }

    /// <summary>
    /// D21: brings a dead player back with full HP at the respawn point.
    /// shortcut: the zone origin until the starting city and its messenger (registered respawn city) exist.
    /// </summary>
    void Respawn(Player p)
    {
        if (p.Hp > 0 || CurrentTick < p.RespawnTick) return;
        p.Hp = p.MaxHp;
        (p.X, p.Y, p.Z) = (0, 0, 0);
    }

    static uint Ticks(float seconds) => (uint)MathF.Ceiling(seconds * TickRate);
    static float Distance(float x1, float z1, float x2, float z2) => MathF.Sqrt((x1 - x2) * (x1 - x2) + (z1 - z2) * (z1 - z2));

    static double StatValue(BaseStats s, Stat stat) => stat switch
    {
        Stat.Power => s.Power, Stat.Agility => s.Agility, Stat.Intellect => s.Intellect,
        Stat.Vitality => s.Vitality, Stat.Spirit => s.Spirit, _ => 0,
    };

    static (int, int) CellOf(float x, float z) => ((int)MathF.Floor(x / CellSize), (int)MathF.Floor(z / CellSize));

    /// <summary>Sends to every player whose interest area (its cell and the 8 around it) contains the point.</summary>
    void SendNear(float x, float z, IServerMessage msg)
    {
        var (cx, cz) = CellOf(x, z);
        foreach (var p in players.Values)
        {
            var (px, pz) = Cell(p);
            if (Math.Abs(px - cx) <= 1 && Math.Abs(pz - cz) <= 1) Send(p.Peer, msg);
        }
    }

    static (int, int) Cell(Player p) => ((int)MathF.Floor(p.X / CellSize), (int)MathF.Floor(p.Z / CellSize));

    void Broadcast()
    {
        var grid = new Dictionary<(int, int), List<EntityState>>();
        foreach (var p in players.Values)
        {
            if (!grid.TryGetValue(Cell(p), out var list)) grid[Cell(p)] = list = [];
            list.Add(new EntityState(p.EntityId, p.X, p.Y, p.Z, p.Yaw, p.Hp, p.MaxHp));
        }
        foreach (var m in monsters.Values)
        {
            if (!m.Alive) continue;
            if (!grid.TryGetValue(CellOf(m.X, m.Z), out var list)) grid[CellOf(m.X, m.Z)] = list = [];
            list.Add(new EntityState(m.EntityId, m.X, 0, m.Z, m.Yaw, m.Hp, m.MaxHp, EntityKind.Monster));
        }
        foreach (var p in players.Values)
        {
            var (cx, cz) = Cell(p);
            var visible = new List<EntityState>();
            for (var dx = -1; dx <= 1; dx++)
                for (var dz = -1; dz <= 1; dz++)
                    if (grid.TryGetValue((cx + dx, cz + dz), out var list)) visible.AddRange(list);
            Send(p.Peer, new EntitySnapshot(CurrentTick, p.LastProcessedSeq, [.. visible]));
        }
    }

    // shortcut: snapshots go reliable-ordered so LiteNetLib can fragment large ones; switch to sequenced once
    // interest management keeps snapshots under one MTU.
    static void Send(NetPeer peer, IServerMessage m) => peer.Send(Protocol.Write(m), DeliveryMethod.ReliableOrdered);

    public void Dispose() => net.Stop();
}
