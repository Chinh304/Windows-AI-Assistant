using Mimo.Core.Desktop;
namespace Mimo.Application.Desktop;

public static class PlacementPolicy
{
    public static double SafeSize(double value) => double.IsFinite(value) ? Math.Clamp(value, 96, 256) : 160;

    public static PixelRect Restore(DesktopSettings settings, IReadOnlyList<MonitorArea> monitors)
    {
        if (monitors.Count == 0 || monitors.Any(x => !x.WorkArea.IsValid || !double.IsFinite(x.Scale) || x.Scale <= 0))
            throw new ArgumentException("Cần ít nhất một vùng màn hình hợp lệ.", nameof(monitors));
        var hasPoint = settings.X is double x && double.IsFinite(x) &&
            settings.Y is double y && double.IsFinite(y);
        var monitor = monitors.FirstOrDefault(m => m.Id == settings.MonitorId)
            ?? (hasPoint ? monitors.FirstOrDefault(m =>
                settings.X >= m.WorkArea.X && settings.X < m.WorkArea.Right &&
                settings.Y >= m.WorkArea.Y && settings.Y < m.WorkArea.Bottom) : null)
            ?? monitors[0];
        var size = Math.Min(SafeSize(settings.SizeDip) * monitor.Scale,
            Math.Min(monitor.WorkArea.Width, monitor.WorkArea.Height));
        var left = hasPoint ? settings.X!.Value : monitor.WorkArea.Right - size - 24 * monitor.Scale;
        var top = hasPoint ? settings.Y!.Value : monitor.WorkArea.Bottom - size - 24 * monitor.Scale;
        return Clamp(new PixelRect(left, top, size, size), monitor.WorkArea);
    }

    public static PixelRect Clamp(PixelRect window, PixelRect workArea)
    {
        if (!window.IsValid || !workArea.IsValid) throw new ArgumentException("Vùng cửa sổ không hợp lệ.");
        var width = Math.Min(window.Width, workArea.Width);
        var height = Math.Min(window.Height, workArea.Height);
        return new PixelRect(Math.Clamp(window.X, workArea.X, workArea.Right - width),
            Math.Clamp(window.Y, workArea.Y, workArea.Bottom - height), width, height);
    }

    public static PixelRect PlacePanel(PixelRect mascot, PixelRect area, double width, double height, double gap)
    {
        var x = mascot.X - width - gap;
        if (x < area.X) x = mascot.Right + gap;
        return Clamp(new PixelRect(x, mascot.Bottom - height, width, height), area);
    }
}
