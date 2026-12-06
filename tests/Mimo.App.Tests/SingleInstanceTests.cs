using Mimo.App.Desktop;

namespace Mimo.App.Tests;

public sealed class SingleInstanceTests
{
    [Fact]
    public void SecondLaunchCanSignalRepeatedlyAndListenerReleasesChannelOnExit()
    {
        var name = "MIMO.Test." + Guid.NewGuid().ToString("N");
        using var received = new AutoResetEvent(false);
        using (var listener = new SingleInstanceSignal(name, () => received.Set()))
        {
            for (var i = 0; i < 25; i++)
            {
                Assert.True(SingleInstanceSignal.TryActivate(name));
                Assert.True(received.WaitOne(TimeSpan.FromSeconds(5)));
            }
        }
        using var replacement = new SingleInstanceSignal(name, () => received.Set());
        Assert.True(SingleInstanceSignal.TryActivate(name));
        Assert.True(received.WaitOne(TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public void InvalidByteDoesNotActivateAndTheNextClientCanStillConnect()
    {
        var name = "MIMO.Test." + Guid.NewGuid().ToString("N");
        using var received = new AutoResetEvent(false);
        var count = 0;
        using var listener = new SingleInstanceSignal(name, () => { Interlocked.Increment(ref count); received.Set(); });
        using (var client = new System.IO.Pipes.NamedPipeClientStream(".", name, System.IO.Pipes.PipeDirection.Out,
            System.IO.Pipes.PipeOptions.CurrentUserOnly))
        {
            client.Connect(1500);
            client.WriteByte(0);
            client.Flush();
        }
        Assert.True(SingleInstanceSignal.TryActivate(name));
        Assert.True(received.WaitOne(TimeSpan.FromSeconds(5)));
        Assert.Equal(1, Volatile.Read(ref count));
    }
}
