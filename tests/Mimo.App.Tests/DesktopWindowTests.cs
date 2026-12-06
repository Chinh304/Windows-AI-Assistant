using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using Mimo.App.Desktop;
using Mimo.Core.Desktop;

namespace Mimo.App.Tests;

public sealed class DesktopWindowTests
{
    [DllImport("gdi32.dll")] private static extern nint CreateRectRgn(int l, int t, int r, int b);
    [DllImport("user32.dll")] private static extern int GetWindowRgn(nint window, nint region);
    [DllImport("gdi32.dll")] private static extern bool PtInRegion(nint region, int x, int y);

    [Fact]
    public void NativeMascotKeepsPhysicalPlacementAndClickThroughCornersAfterResize()
    {
        OnSta(() =>
        {
            var mascot = new MascotWindow();
            try
            {
                var handle = new WindowInteropHelper(mascot).EnsureHandle();
                var area = MonitorLayout.All()[0];
                var settings = new DesktopSettings(area.WorkArea.X + 40, area.WorkArea.Y + 40, 96, area.Id, ReducedMotion: true);
                mascot.Apply(settings);
                mascot.Show();
                Pump();
                foreach (var size in new[] { 96, 256 })
                {
                    settings = settings with { SizeDip = size };
                    mascot.Apply(settings);
                    Pump();
                    var bounds = MonitorLayout.Bounds(mascot);
                    Assert.Equal(Math.Round(size * area.Scale), bounds.Width);
                    Assert.Equal(bounds.Width, bounds.Height);
                    Assert.Equal(settings.X, bounds.X);
                    Assert.Equal(settings.Y, bounds.Y);
                    var region = CreateRectRgn(0, 0, 0, 0);
                    try
                    {
                        Assert.True(GetWindowRgn(handle, region) > 0);
                        Assert.False(PtInRegion(region, 0, 0));
                        Assert.True(PtInRegion(region, (int)bounds.Width / 2, (int)bounds.Height / 2));
                    }
                    finally { NativeMethods.DeleteObject(region); }
                }
                Assert.False(mascot.ShowActivated);
                Assert.False(mascot.ShowInTaskbar);
                Assert.True((NativeMethods.GetWindowLongPtr(handle, -20).ToInt64() & 0x08000000) != 0);
            }
            finally { mascot.Close(); }
            Assert.False(MonitorLayout.Bounds(mascot).IsValid); // Shutdown cannot save an invalid (0,0) rectangle.
        });
    }

    [Fact]
    public void HotkeyConflictKeepsOldRegistrationAndDisposeReleasesIt()
    {
        OnSta(() =>
        {
            using var first = new HwndSource(new HwndSourceParameters("MIMO hotkey test"));
            using var other = new HwndSource(new HwndSourceParameters("MIMO conflict test"));
            using var hotkey = new GlobalHotkey(first);
            var current = Enumerable.Range('A', 26).Select(k => new HotkeyGesture(7, (uint)k)).First(hotkey.TrySet);
            var reserved = Enumerable.Range('A', 26).Where(k => k != current.VirtualKey)
                .Select(k => new HotkeyGesture(7, (uint)k))
                .First(g => NativeMethods.RegisterHotKey(other.Handle, 1, g.Modifiers | 0x4000, g.VirtualKey));
            try
            {
                Assert.False(hotkey.TrySet(reserved));
                Assert.False(NativeMethods.RegisterHotKey(other.Handle, 2, current.Modifiers | 0x4000, current.VirtualKey));
                hotkey.Dispose();
                Assert.True(NativeMethods.RegisterHotKey(other.Handle, 2, current.Modifiers | 0x4000, current.VirtualKey));
            }
            finally
            {
                NativeMethods.UnregisterHotKey(other.Handle, 1);
                NativeMethods.UnregisterHotKey(other.Handle, 2);
            }
        });
    }

    private static void Pump()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, () => frame.Continue = false);
        Dispatcher.PushFrame(frame);
    }

    private static void OnSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception ex) { failure = ex; }
            finally { Dispatcher.CurrentDispatcher.InvokeShutdown(); }
        })
        { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "Native desktop test timed out.");
        if (failure is not null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
