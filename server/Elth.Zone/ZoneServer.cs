using Elth.Shared.Net;
using LiteNetLib;

namespace Elth.Zone;

public sealed record SpawnInfo(long CharacterId, float X, float Y, float Z, int Hp, int MaxHp);

/// <summary>Loads the character an account plays in this zone. Null means "no character here".</summary>
public interface ICharacterSource
{
    Task<SpawnInfo?> LoadForAccount(long accountId);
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
    public const int TickRate = 20;
    public const float TickSeconds = 1f / TickRate;
    public const float MoveSpeed = 5f;                 // metres per second; starter value
    public const string ConnectionKey = "elth";

    sealed class Player(NetPeer peer, uint entityId, SpawnInfo spawn)
    {
        public NetPeer Peer { get; } = peer;
        public uint EntityId { get; } = entityId;
        public long CharacterId { get; } = spawn.CharacterId;
        public float X = spawn.X, Y = spawn.Y, Z = spawn.Z, Yaw;
        public int Hp = spawn.Hp, MaxHp = spawn.MaxHp;
        public MoveInput? LastInput;
        public uint LastProcessedSeq;
    }

    readonly NetManager net;
    readonly TokenService tokens;
    readonly ICharacterSource characters;
    readonly Dictionary<int, Player> players = [];                 // by peer id
    readonly List<(NetPeer Peer, Task<(long? Account, SpawnInfo? Spawn)> Work)> pendingHandshakes = [];
    readonly HashSet<int> handshaking = [];
    uint nextEntityId = 1;

    public uint CurrentTick { get; private set; }
    public int PlayerCount => players.Count;
    public int Port => net.LocalPort;

    public ZoneServer(TokenService tokens, ICharacterSource characters)
    {
        this.tokens = tokens;
        this.characters = characters;
        var listener = new EventBasedNetListener();
        listener.ConnectionRequestEvent += r => r.AcceptIfKey(ConnectionKey);
        listener.NetworkReceiveEvent += (peer, reader, _, _) =>
        {
            var bytes = reader.GetRemainingBytes();
            reader.Recycle();
            OnMessage(peer, bytes);
        };
        listener.PeerDisconnectedEvent += (peer, _) => { players.Remove(peer.Id); handshaking.Remove(peer.Id); };
        net = new NetManager(listener) { AutoRecycle = false };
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
        foreach (var p in players.Values) Move(p);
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
                if (m.Seq > player.LastProcessedSeq) player.LastInput = m;   // drop stale or replayed inputs
                break;
            case SkillIntent when player is not null:
                break; // skill handling arrives with task 27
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
        }
    }

    /// <summary>The rejection travels as the disconnect payload, so it cannot be lost behind the disconnect.</summary>
    void Reject(NetPeer peer, string reason) => net.DisconnectPeer(peer, Protocol.Write(new HandshakeResult(false, 0, reason)));

    static void Move(Player p)
    {
        if (p.LastInput is not { } m) return;
        // Protocol.ReadClient already rejects direction length > 1, so speed can never exceed MoveSpeed.
        p.X += m.DirX * MoveSpeed * TickSeconds;
        p.Z += m.DirZ * MoveSpeed * TickSeconds;
        if (m.DirX != 0 || m.DirZ != 0) p.Yaw = MathF.Atan2(m.DirX, m.DirZ) * 180 / MathF.PI;
        p.LastProcessedSeq = m.Seq;
    }

    void Broadcast()
    {
        // shortcut: every player sees every entity; interest management by grid cells comes with task 23.
        var states = players.Values.Select(p => new EntityState(p.EntityId, p.X, p.Y, p.Z, p.Yaw, p.Hp, p.MaxHp)).ToArray();
        foreach (var p in players.Values)
            Send(p.Peer, new EntitySnapshot(CurrentTick, p.LastProcessedSeq, states));
    }

    // shortcut: snapshots go reliable-ordered so LiteNetLib can fragment large ones; switch to sequenced once
    // interest management keeps snapshots under one MTU.
    static void Send(NetPeer peer, IServerMessage m) => peer.Send(Protocol.Write(m), DeliveryMethod.ReliableOrdered);

    public void Dispose() => net.Stop();
}
