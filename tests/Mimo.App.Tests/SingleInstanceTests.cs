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
            for (var i = 0; i < 3; i++)
            {
                Assert.True(SingleInstanceSignal.TryActivate(name));
                Assert.True(received.WaitOne(TimeSpan.FromSeconds(5)));
            }
        }
        using var replacement = new SingleInstanceSignal(name, () => received.Set());
        Assert.True(SingleInstanceSignal.TryActivate(name));
        Assert.True(received.WaitOne(TimeSpan.FromSeconds(5)));
    }
}
