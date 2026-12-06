using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using Mimo.App.Avatar;
using Mimo.Application.Desktop;
using Mimo.Core.Desktop;

namespace Mimo.App.Desktop;

internal sealed class MascotWindow : Window
{
    public AvatarView Avatar { get; } = new();
    public event Action? Clicked;
    public event Action? PlacementChanged;
    public event Action? DisplayChanged;
    private nint handle;
    private HwndSource? source;
    private bool pointerDown, dragged;
    private NativeMethods.Point startCursor;
    private PixelRect startRect;
    private (int Width, int Height) regionSize;
    public bool IsDragging => pointerDown && dragged;
    public HwndSource Source => source ?? throw new InvalidOperationException("Mascot window is not initialized.");

    public MascotWindow()
    {
        Title = "MIMO Desktop"; Width = Height = 160;
        AllowsTransparency = true; Background = Brushes.Transparent; WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; ShowActivated = false; Topmost = true;
        Content = Avatar; Avatar.ToolTip = "Nhấp để mở MIMO · Kéo để di chuyển · Chuột phải để tùy chỉnh";
        SourceInitialized += (_, _) =>
        {
            handle = new WindowInteropHelper(this).Handle;
            source = HwndSource.FromHwnd(handle); source.AddHook(Hook);
            var style = NativeMethods.GetWindowLongPtr(handle, -20).ToInt64();
            NativeMethods.SetWindowLongPtr(handle, -20, new nint(style | 0x08000000 | 0x80));
        };
        SizeChanged += (_, _) => UpdateRegion();
        MouseLeftButtonDown += PointerDown;
        MouseMove += PointerMove;
        MouseLeftButtonUp += PointerUp;
        LostMouseCapture += (_, _) => pointerDown = false;
        Closed += (_, _) => { if (source is not null) source.RemoveHook(Hook); };
    }
    public void Apply(DesktopSettings settings)
    {
        Topmost = settings.AlwaysOnTop;
        Avatar.ExpressionKey = settings.ExpressionKey; Avatar.ReducedMotion = settings.ReducedMotion;
        var rect = PlacementPolicy.Restore(settings, MonitorLayout.All());
        MonitorLayout.Move(this, rect, settings.AlwaysOnTop);
        UpdateRegion();
    }
    public void EnsureVisibleOnScreen()
    {
        var current = MonitorLayout.Current(this);
        MonitorLayout.Move(this, PlacementPolicy.Clamp(MonitorLayout.Bounds(this), current.WorkArea), Topmost);
        UpdateRegion(); PlacementChanged?.Invoke();
    }
    private void UpdateRegion()
    {
        if (handle == 0) return;
        var rect = MonitorLayout.Bounds(this);
        var w = (int)rect.Width; var h = (int)rect.Height;
        if (w <= 0 || h <= 0 || regionSize == (w, h)) return;
        regionSize = (w, h);
        var region = NativeMethods.CreateRoundRectRgn((int)(w * .025), (int)(h * .02), (int)(w * .975) + 1, (int)(h * .96) + 1, (int)(w * .49), (int)(h * .49));
        if (region != 0 && NativeMethods.SetWindowRgn(handle, region, true) == 0) NativeMethods.DeleteObject(region);
    }
    private nint Hook(nint hwnd, int message, nint wParam, nint lParam, ref bool handled)
    {
        if (message == 0x0021) { handled = true; return 3; } // MA_NOACTIVATE: clicking the mascot does not take keyboard focus.
        if (message is 0x02E0 or 0x007E or 0x001A)
            Dispatcher.BeginInvoke(() => DisplayChanged?.Invoke());
        return 0;
    }
    private void PointerDown(object sender, MouseButtonEventArgs e)
    {
        if (!NativeMethods.GetCursorPos(out startCursor)) return;
        startRect = MonitorLayout.Bounds(this); pointerDown = true; dragged = false;
        CaptureMouse(); e.Handled = true;
    }
    private void PointerMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (!pointerDown || e.LeftButton != MouseButtonState.Pressed || !NativeMethods.GetCursorPos(out var point)) return;
        var dx = point.X - startCursor.X; var dy = point.Y - startCursor.Y;
        var scale = NativeMethods.GetDpiForWindow(handle) / 96.0;
        if (!dragged && Math.Abs(dx) < SystemParameters.MinimumHorizontalDragDistance * scale && Math.Abs(dy) < SystemParameters.MinimumVerticalDragDistance * scale) return;
        dragged = true;
        NativeMethods.SetWindowPos(handle, 0, (int)startRect.X + dx, (int)startRect.Y + dy, 0, 0,
            NativeMethods.NoSize | NativeMethods.NoZOrder | NativeMethods.NoActivate);
        e.Handled = true;
    }
    private void PointerUp(object sender, MouseButtonEventArgs e)
    {
        if (!pointerDown) return;
        var wasDragged = dragged;
        pointerDown = false; ReleaseMouseCapture();
        if (wasDragged) EnsureVisibleOnScreen(); else Clicked?.Invoke();
        e.Handled = true;
    }
}
