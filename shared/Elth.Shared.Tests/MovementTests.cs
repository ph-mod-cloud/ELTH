using Elth.Shared.Net;

namespace Elth.Shared.Tests;

public class MovementTests
{
    [Fact]
    public void OneTickMovesSpeedTimesTickLength()
    {
        var (x, z) = Movement.Step(0, 0, 1, 0);
        Assert.Equal(0.25f, x, 5);
        Assert.Equal(0f, z);
    }

    [Fact]
    public void OverLongDirectionIsClampedToFullSpeed()
    {
        var (x, z) = Movement.Step(0, 0, 30, 40);
        Assert.Equal(0.15f, x, 5);
        Assert.Equal(0.20f, z, 5);
    }

    [Fact]
    public void PredictionMatchesServerWhenNothingIsLost()
    {
        var p = new ClientPrediction();
        var (sx, sz) = (0f, 0f);
        for (var i = 0; i < 10; i++)
        {
            var input = p.Apply(0.6f, 0.8f);
            (sx, sz) = Movement.Step(sx, sz, input.DirX, input.DirZ);
            p.Reconcile(sx, sz, input.Seq);
        }
        Assert.Equal(sx, p.X, 5);
        Assert.Equal(sz, p.Z, 5);
        Assert.Equal(0, p.PendingCount);
    }

    [Fact]
    public void ReconcileReplaysInputsTheServerHasNotProcessed()
    {
        var p = new ClientPrediction();
        for (var i = 0; i < 5; i++) p.Apply(1, 0);   // seq 1..5, predicted x = 1.25

        // Server processed seq 1..2 but corrected the position (for example it blocked part of the move).
        p.Reconcile(serverX: 0.3f, serverZ: 0f, lastProcessedInputSeq: 2);

        Assert.Equal(3, p.PendingCount);
        Assert.Equal(0.3f + 3 * 0.25f, p.X, 5);
    }

    [Fact]
    public void StaleSnapshotDoesNotDropNewerInputs()
    {
        var p = new ClientPrediction();
        p.Apply(0, 1);
        p.Apply(0, 1);
        p.Reconcile(0, 0, 0);
        Assert.Equal(2, p.PendingCount);
        Assert.Equal(0.5f, p.Z, 5);
    }
}
