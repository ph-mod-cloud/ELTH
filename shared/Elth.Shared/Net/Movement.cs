namespace Elth.Shared.Net;

/// <summary>
/// Movement rule shared by the zone server (authoritative) and the client (prediction only).
/// One tick moves a player by direction * speed * tick length; a direction longer than 1 is clamped to 1.
/// </summary>
public static class Movement
{
    public const int TickRate = 20;
    public const float TickSeconds = 1f / TickRate;
    public const float MoveSpeed = 5f; // metres per second; starter value

    public static (float X, float Z) Step(float x, float z, float dirX, float dirZ)
    {
        var lenSq = dirX * dirX + dirZ * dirZ;
        if (lenSq > 1f)
        {
            var len = MathF.Sqrt(lenSq);
            (dirX, dirZ) = (dirX / len, dirZ / len);
        }
        return (x + dirX * MoveSpeed * TickSeconds, z + dirZ * MoveSpeed * TickSeconds);
    }
}

/// <summary>
/// Client-side prediction with server reconciliation. The client applies each input at once for
/// responsiveness, keeps the inputs the server has not processed yet, and when a snapshot arrives
/// it takes the server position and replays the unprocessed inputs on top of it.
/// The server stays authoritative: the predicted position is never sent.
/// </summary>
public sealed class ClientPrediction
{
    private readonly List<MoveInput> _pending = [];
    private uint _nextSeq = 1;

    public float X { get; private set; }
    public float Z { get; private set; }
    public int PendingCount => _pending.Count;

    public ClientPrediction(float x = 0, float z = 0) => (X, Z) = (x, z);

    /// <summary>Creates the input for this tick, applies it locally, and returns it to send to the server.</summary>
    public MoveInput Apply(float dirX, float dirZ)
    {
        var input = new MoveInput(_nextSeq++, dirX, dirZ);
        _pending.Add(input);
        (X, Z) = Movement.Step(X, Z, dirX, dirZ);
        return input;
    }

    /// <summary>Resets to the server position for the last processed input, then replays the newer inputs.</summary>
    public void Reconcile(float serverX, float serverZ, uint lastProcessedInputSeq)
    {
        _pending.RemoveAll(i => i.Seq <= lastProcessedInputSeq);
        (X, Z) = (serverX, serverZ);
        foreach (var i in _pending) (X, Z) = Movement.Step(X, Z, i.DirX, i.DirZ);
    }
}
