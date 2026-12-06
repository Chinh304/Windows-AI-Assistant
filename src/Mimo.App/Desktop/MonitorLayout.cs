using System.Windows;
using System.Windows.Interop;
using Mimo.Core.Desktop;
using Forms = System.Windows.Forms;

namespace Mimo.App.Desktop;

internal static class MonitorLayout
{
    public static IReadOnlyList<MonitorArea> All()
        => Forms.Screen.AllScreens.OrderByDescending(x => x.Primary).Select(screen =>
        {
            var area = screen.WorkingArea;
            var handle = NativeMethods.MonitorFromPoint(new() { X = area.Left + area.Width / 2, Y = area.Top + area.Height / 2 }, 2);
            var result = NativeMethods.GetDpiForMonitor(handle, 0, out var dpi, out _);
            return new MonitorArea(screen.DeviceName, new PixelRect(area.X, area.Y, area.Width, area.Height), result == 0 && dpi > 0 ? dpi / 96.0 : 1);
        }).ToArray();

    public static PixelRect Bounds(Window window)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (handle == 0 || !NativeMethods.GetWindowRect(handle, out var rect)) return default;
        return new PixelRect(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
    }
    public static MonitorArea Current(Window window)
    {
        var handle = new WindowInteropHelper(window).Handle;
        var screen = Forms.Screen.FromHandle(handle);
        var area = screen.WorkingArea;
        var dpi = NativeMethods.GetDpiForWindow(handle);
        return new(screen.DeviceName, new PixelRect(area.X, area.Y, area.Width, area.Height), dpi > 0 ? dpi / 96.0 : 1);
    }
    public static void Move(Window window, PixelRect rect, bool topmost)
    {
        NativeMethods.SetWindowPos(new WindowInteropHelper(window).Handle, topmost ? new nint(-1) : new nint(-2),
            (int)Math.Round(rect.X), (int)Math.Round(rect.Y), (int)Math.Round(rect.Width), (int)Math.Round(rect.Height), NativeMethods.NoActivate);
    }
}
