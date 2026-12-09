using Elth.Shared.Net;

public class ProtocolTests
{
    public static TheoryData<IMessage> Messages() =>
    [
        new Handshake(Protocol.Version, "header.payload.signature"),
        new MoveInput(42, 0.6f, -0.8f),
        new SkillIntent(7, "race_a_trainee_strike", 1001),
        new HandshakeResult(true, 1001, ""),
        new EntitySnapshot(900, 41, [new(1001, 1.5f, 0, -3, 90, 80, 100), new(2002, 4, 0, 4, 0, 10, 10, EntityKind.Monster)]),
        new DamageEvent(900, 1001, 2002, 37, true),
        new SkillRejected(7, "on cooldown"),
        new SpendSkillPoint(8, "race_a_trainee_strike"),
        new ProgressUpdate(12, 3400, 15, 4),
        new SkillRankUpdate("race_a_trainee_strike", 3),
        new MonsterInfo(2002, "PLACEHOLDER_Ember Imp", 4),
    ];

    [Theory, MemberData(nameof(Messages))]
    public void RoundTrip(IMessage m)
    {
        var bytes = Protocol.Write(m);
        IMessage back = m is IClientMessage ? Protocol.ReadClient(bytes) : Protocol.ReadServer(bytes);
        Assert.Equal(m, back);
    }

    [Fact]
    public void ServerRejectsServerMessagesFromClient() =>
        Assert.Throws<ProtocolException>(() => Protocol.ReadClient(Protocol.Write(new DamageEvent(1, 1, 2, 999_999, true))));

    [Theory]
    [InlineData(float.NaN, 0f)] [InlineData(0f, float.PositiveInfinity)]
    public void NonFiniteDirectionIsRejected(float x, float z) =>
        Assert.Throws<ProtocolException>(() => Protocol.ReadClient(Protocol.Write(new MoveInput(1, x, z))));

    [Fact]
    public void MalformedBytesAreRejected()
    {
        var good = Protocol.Write(new SkillIntent(1, "x", 2));
        Assert.Throws<ProtocolException>(() => Protocol.ReadClient(good[..^1]));
        Assert.Throws<ProtocolException>(() => Protocol.ReadClient([.. good, 0]));
        Assert.Throws<ProtocolException>(() => Protocol.ReadClient([200]));
        Assert.Throws<ProtocolException>(() => Protocol.ReadClient([]));
        Assert.Throws<ProtocolException>(() => Protocol.ReadClient([(byte)MessageType.Handshake, 1, 0, 0xFF, 0xFF]));
    }
}
