namespace Mimo.Core.Desktop;

/// <summary>Coordinates are physical desktop pixels, not WPF DIPs.</summary>
public readonly record struct PixelRect(double X, double Y, double Width, double Height)
{
    public double Right => X + Width;
    public double Bottom => Y + Height;
    public bool IsValid => double.IsFinite(X) && double.IsFinite(Y) &&
        double.IsFinite(Width) && double.IsFinite(Height) && Width > 0 && Height > 0;
}
public sealed record MonitorArea(string Id, PixelRect WorkArea, double Scale = 1);
public sealed record DesktopSettings(
    double? X = null, double? Y = null, double SizeDip = 160,
    string? MonitorId = null, bool AlwaysOnTop = true,
    bool ReducedMotion = false, string Hotkey = "Ctrl+Alt+M",
    string ExpressionKey = "smile", bool MascotVisible = true);
