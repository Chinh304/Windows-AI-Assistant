using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using Mimo.App.ViewModels;

namespace Mimo.App;

public partial class MainWindow : Window
{
    public event Action? DesktopSettingsRequested;
    public event Action? HiddenToTray;
    private bool exiting;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent(); DataContext = viewModel;
        Closing += OnClosing;
        PreviewKeyDown += (_, e) => { if (e.Key == Key.Escape) { Hide(); HiddenToTray?.Invoke(); e.Handled = true; } };
    }
    private void OnClosing(object? sender, CancelEventArgs args)
    {
        if (exiting) return;
        args.Cancel = true; Hide(); HiddenToTray?.Invoke();
    }
    public void CloseForExit() { exiting = true; Close(); }
    private void CustomizeClicked(object sender, RoutedEventArgs args) => DesktopSettingsRequested?.Invoke();
    private void ExitClicked(object sender, RoutedEventArgs args) => System.Windows.Application.Current.Shutdown();
    private void HideClicked(object sender, RoutedEventArgs args) { Hide(); HiddenToTray?.Invoke(); }
}
