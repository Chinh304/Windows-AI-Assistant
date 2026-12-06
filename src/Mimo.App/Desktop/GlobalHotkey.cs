using System.Windows.Interop;
using Mimo.Core.Desktop;
namespace Mimo.App.Desktop;

internal sealed class GlobalHotkey : IDisposable
{
    private readonly HwndSource source;
    private int currentId, nextId = 0x1100;
    private HotkeyGesture? current;
    public event Action? Pressed;
    public GlobalHotkey(HwndSource source) { this.source = source; source.AddHook(Hook); }
    public bool TrySet(HotkeyGesture gesture)
    {
        if (current == gesture) return true;
        var next = ++nextId;
        if (!NativeMethods.RegisterHotKey(source.Handle, next, gesture.Modifiers | 0x4000, gesture.VirtualKey)) return false;
        if (currentId != 0) NativeMethods.UnregisterHotKey(source.Handle, currentId);
        currentId = next; current = gesture; return true;
    }
    private nint Hook(nint hwnd, int message, nint wParam, nint lParam, ref bool handled)
    {
        if (message == 0x0312 && (int)wParam == currentId) { handled = true; Pressed?.Invoke(); }
        return 0;
    }
    public void Dispose()
    {
        if (currentId != 0) NativeMethods.UnregisterHotKey(source.Handle, currentId);
        currentId = 0; current = null;
        source.RemoveHook(Hook);
    }
}
