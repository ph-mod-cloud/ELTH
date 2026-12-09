using System.Text;

namespace Elth.Shared.Net;

// Wire protocol (task 21). Transport-independent: LiteNetLib carries the bytes.
// Clients send intent only; every result (position, damage, HP) comes from the server.

public enum MessageType : byte
{
    // client -> server (intent)
    Handshake = 1, MoveInput = 2, SkillIntent = 3, SpendSkillPoint = 4,
    // server -> client (results)
    HandshakeResult = 64, EntitySnapshot = 65, DamageEvent = 66, SkillRejected = 67, ProgressUpdate = 68, SkillRankUpdate = 69, MonsterInfo = 70,
}

public interface IMessage { MessageType Type { get; } }
public interface IClientMessage : IMessage;
public interface IServerMessage : IMessage;

public sealed record Handshake(ushort ProtocolVersion, string Token) : IClientMessage
{ public MessageType Type => MessageType.Handshake; }

/// <summary>Desired move direction (length up to 1) for one input tick. Never a position.</summary>
public sealed record MoveInput(uint Seq, float DirX, float DirZ) : IClientMessage
{ public MessageType Type => MessageType.MoveInput; }

public sealed record SkillIntent(uint Seq, string SkillId, uint TargetEntityId) : IClientMessage
{ public MessageType Type => MessageType.SkillIntent; }

/// <summary>Task 28: raise one skill by one rank. The server checks level gates and Skill Points; rejections come back as SkillRejected.</summary>
public sealed record SpendSkillPoint(uint Seq, string SkillId) : IClientMessage
{ public MessageType Type => MessageType.SpendSkillPoint; }

public sealed record HandshakeResult(bool Accepted, uint PlayerEntityId, string Reason) : IServerMessage
{ public MessageType Type => MessageType.HandshakeResult; }

public enum EntityKind : byte { Player, Monster }

public readonly record struct EntityState(uint Id, float X, float Y, float Z, float Yaw, int Hp, int MaxHp, EntityKind Kind = EntityKind.Player);

public sealed record EntitySnapshot(uint Tick, uint LastProcessedInputSeq, EntityState[] Entities) : IServerMessage
{
    public MessageType Type => MessageType.EntitySnapshot;
    public bool Equals(EntitySnapshot? o) => o is not null && Tick == o.Tick
        && LastProcessedInputSeq == o.LastProcessedInputSeq && Entities.SequenceEqual(o.Entities);
    public override int GetHashCode() => HashCode.Combine(Tick, LastProcessedInputSeq, Entities.Length);
}

public sealed record DamageEvent(uint Tick, uint SourceId, uint TargetId, int Amount, bool Crit) : IServerMessage
{ public MessageType Type => MessageType.DamageEvent; }

public sealed record SkillRejected(uint Seq, string Reason) : IServerMessage
{ public MessageType Type => MessageType.SkillRejected; }

/// <summary>The player's own progression values, sent at spawn and whenever one changes. Kept as separate fields.</summary>
public sealed record ProgressUpdate(int Level, long Xp, int Jp, int UnspentSkillPoints) : IServerMessage
{ public MessageType Type => MessageType.ProgressUpdate; }

public sealed record SkillRankUpdate(string SkillId, int SkillLevel) : IServerMessage
{ public MessageType Type => MessageType.SkillRankUpdate; }

/// <summary>A monster's name and level, sent once per monster when a player joins, for the target frame.</summary>
public sealed record MonsterInfo(uint EntityId, string Name, int Level) : IServerMessage
{ public MessageType Type => MessageType.MonsterInfo; }

public sealed class ProtocolException(string message) : Exception(message);

public static class Protocol
{
    public const ushort Version = 3;   // 2: EntityState.Kind, 3: MonsterInfo
    public const int MaxStringBytes = 2048;       // JWTs fit; bounds what a client can make the server allocate
    public const int MaxSnapshotEntities = 1024;

    public static byte[] Write(IMessage m)
    {
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms, Encoding.UTF8);
        w.Write((byte)m.Type);
        switch (m)
        {
            case Handshake h: w.Write(h.ProtocolVersion); WriteString(w, h.Token); break;
            case MoveInput mi: w.Write(mi.Seq); w.Write(mi.DirX); w.Write(mi.DirZ); break;
            case SkillIntent s: w.Write(s.Seq); WriteString(w, s.SkillId); w.Write(s.TargetEntityId); break;
            case HandshakeResult r: w.Write(r.Accepted); w.Write(r.PlayerEntityId); WriteString(w, r.Reason); break;
            case EntitySnapshot s:
                w.Write(s.Tick); w.Write(s.LastProcessedInputSeq); w.Write((ushort)s.Entities.Length);
                foreach (var e in s.Entities)
                { w.Write(e.Id); w.Write(e.X); w.Write(e.Y); w.Write(e.Z); w.Write(e.Yaw); w.Write(e.Hp); w.Write(e.MaxHp); w.Write((byte)e.Kind); }
                break;
            case DamageEvent d: w.Write(d.Tick); w.Write(d.SourceId); w.Write(d.TargetId); w.Write(d.Amount); w.Write(d.Crit); break;
            case SkillRejected s: w.Write(s.Seq); WriteString(w, s.Reason); break;
            case SpendSkillPoint s: w.Write(s.Seq); WriteString(w, s.SkillId); break;
            case ProgressUpdate u: w.Write(u.Level); w.Write(u.Xp); w.Write(u.Jp); w.Write(u.UnspentSkillPoints); break;
            case SkillRankUpdate u: WriteString(w, u.SkillId); w.Write(u.SkillLevel); break;
            case MonsterInfo i: w.Write(i.EntityId); WriteString(w, i.Name); w.Write(i.Level); break;
            default: throw new ProtocolException($"unknown message {m.GetType().Name}");
        }
        return ms.ToArray();
    }

    /// <summary>Server side: reads untrusted client bytes. Only intent messages are accepted.</summary>
    public static IClientMessage ReadClient(byte[] data) =>
        Read(data) as IClientMessage ?? throw new ProtocolException("server message sent by a client");

    /// <summary>Client side: reads server bytes.</summary>
    public static IServerMessage ReadServer(byte[] data) =>
        Read(data) as IServerMessage ?? throw new ProtocolException("client message sent by the server");

    static IMessage Read(byte[] data)
    {
        try
        {
            using var r = new BinaryReader(new MemoryStream(data), Encoding.UTF8);
            IMessage m = (MessageType)r.ReadByte() switch
            {
                MessageType.Handshake => new Handshake(r.ReadUInt16(), ReadString(r)),
                MessageType.MoveInput => ValidMove(new MoveInput(r.ReadUInt32(), r.ReadSingle(), r.ReadSingle())),
                MessageType.SkillIntent => new SkillIntent(r.ReadUInt32(), ReadString(r), r.ReadUInt32()),
                MessageType.HandshakeResult => new HandshakeResult(r.ReadBoolean(), r.ReadUInt32(), ReadString(r)),
                MessageType.EntitySnapshot => ReadSnapshot(r),
                MessageType.DamageEvent => new DamageEvent(r.ReadUInt32(), r.ReadUInt32(), r.ReadUInt32(), r.ReadInt32(), r.ReadBoolean()),
                MessageType.SkillRejected => new SkillRejected(r.ReadUInt32(), ReadString(r)),
                MessageType.SpendSkillPoint => new SpendSkillPoint(r.ReadUInt32(), ReadString(r)),
                MessageType.ProgressUpdate => new ProgressUpdate(r.ReadInt32(), r.ReadInt64(), r.ReadInt32(), r.ReadInt32()),
                MessageType.SkillRankUpdate => new SkillRankUpdate(ReadString(r), r.ReadInt32()),
                MessageType.MonsterInfo => new MonsterInfo(r.ReadUInt32(), ReadString(r), r.ReadInt32()),
                var t => throw new ProtocolException($"unknown message type {(byte)t}"),
            };
            if (r.BaseStream.Position != data.Length) throw new ProtocolException("trailing bytes");
            return m;
        }
        catch (EndOfStreamException) { throw new ProtocolException("message truncated"); }
    }

    /// <summary>Rejects non-finite values only. Over-length directions are a speed hack: the zone clamps and logs them.</summary>
    static MoveInput ValidMove(MoveInput m) =>
        float.IsFinite(m.DirX) && float.IsFinite(m.DirZ) ? m : throw new ProtocolException("invalid move direction");

    static EntitySnapshot ReadSnapshot(BinaryReader r)
    {
        var (tick, seq, count) = (r.ReadUInt32(), r.ReadUInt32(), r.ReadUInt16());
        if (count > MaxSnapshotEntities) throw new ProtocolException("too many entities");
        var list = new EntityState[count];
        for (var i = 0; i < count; i++)
            list[i] = new(r.ReadUInt32(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadInt32(), r.ReadInt32(), ReadKind(r));
        return new EntitySnapshot(tick, seq, list);
    }

    static EntityKind ReadKind(BinaryReader r) =>
        r.ReadByte() is var k && k <= (byte)EntityKind.Monster ? (EntityKind)k : throw new ProtocolException("unknown entity kind");

    static void WriteString(BinaryWriter w, string s)
    {
        var bytes = Encoding.UTF8.GetBytes(s);
        if (bytes.Length > MaxStringBytes) throw new ProtocolException("string too long");
        w.Write((ushort)bytes.Length);
        w.Write(bytes);
    }

    static string ReadString(BinaryReader r)
    {
        var len = r.ReadUInt16();
        if (len > MaxStringBytes) throw new ProtocolException("string too long");
        var bytes = r.ReadBytes(len);
        if (bytes.Length != len) throw new EndOfStreamException();
        return Encoding.UTF8.GetString(bytes);
    }
}
