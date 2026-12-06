using System.Windows;
using Mimo.Core.Desktop;
namespace Mimo.App.Desktop;

public partial class DesktopSettingsWindow : Window
{
    private readonly DesktopSettings original;
    private readonly Func<DesktopSettings, string?> apply;
    public DesktopSettingsWindow(DesktopSettings settings, Func<DesktopSettings, string?> apply)
    {
        InitializeComponent(); original = settings; this.apply = apply;
        SizeSlider.Value = settings.SizeDip; TopmostCheck.IsChecked = settings.AlwaysOnTop;
        MotionCheck.IsChecked = settings.ReducedMotion; ShortcutBox.Text = settings.Hotkey;
    }
    private void ApplyClicked(object sender, RoutedEventArgs args)
    {
        if (!HotkeyGesture.TryParse(ShortcutBox.Text, out var gesture))
        { ErrorText.Text = "Nhập tổ hợp Ctrl/Alt/Shift + một chữ A–Z."; return; }
        var updated = original with
        {
            SizeDip = SizeSlider.Value,
            AlwaysOnTop = TopmostCheck.IsChecked == true,
            ReducedMotion = MotionCheck.IsChecked == true,
            Hotkey = gesture.ToString()
        };
        var error = apply(updated);
        if (error is not null) { ErrorText.Text = error; return; }
        DialogResult = true;
    }
}
