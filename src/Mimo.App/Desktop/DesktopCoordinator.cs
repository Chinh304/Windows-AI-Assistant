using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using Mimo.App.ViewModels;
using Mimo.Core.Avatar;
using Mimo.Core.Desktop;
using Mimo.Infrastructure.Avatar;
using Mimo.Infrastructure.Configuration;
using Mimo.Infrastructure.Storage;
using Forms = System.Windows.Forms;

namespace Mimo.App.Desktop;

internal sealed class DesktopCoordinator : IDisposable
{
    private readonly string dataRoot;
    private readonly DesktopSettingsStore store;
    private DesktopSettings settings;
    private readonly MascotWindow mascot;
    private readonly GlobalHotkey hotkey;
    private readonly TrayIcon tray;
    private readonly Forms.ContextMenuStrip trayMenu;
    private readonly Forms.ToolStripMenuItem visibilityItem;
    private readonly DispatcherTimer displayTimer = new() { Interval = TimeSpan.FromMilliseconds(250) };
    private MainWindow? panel;
    private MainViewModel? viewModel;
    private DesktopSettingsWindow? settingsWindow;
    private bool disposed;
    private bool updatingViewModel;

    public DesktopCoordinator(string dataRoot)
    {
        this.dataRoot = dataRoot;
        store = new DesktopSettingsStore(Path.Combine(dataRoot, "desktop.json"));
        settings = store.Load();
        var loadWarning = store.Warning;
        mascot = new MascotWindow();
        mascot.Clicked += TogglePanel;
        mascot.PlacementChanged += SavePlacement;
        mascot.DisplayChanged += () => { if (disposed) return; displayTimer.Stop(); displayTimer.Start(); };
        displayTimer.Tick += (_, _) =>
        {
            displayTimer.Stop();
            if (mascot.IsDragging) { displayTimer.Start(); return; }
            var bounds = MonitorLayout.Bounds(mascot);
            if (!bounds.IsValid) return;
            settings = settings with { X = bounds.X, Y = bounds.Y, MonitorId = MonitorLayout.Current(mascot).Id };
            mascot.Apply(settings); SavePlacement(); PositionPanel();
        };
        _ = new WindowInteropHelper(mascot).EnsureHandle();
        hotkey = new GlobalHotkey(mascot.Source);
        hotkey.Pressed += TogglePanel;
        var registered = HotkeyGesture.TryParse(settings.Hotkey, out var gesture) && hotkey.TrySet(gesture);
        trayMenu = new Forms.ContextMenuStrip();
        trayMenu.Items.Add("Mở bảng MIMO", null, (_, _) => ShowPanel());
        visibilityItem = new Forms.ToolStripMenuItem("Ẩn mascot", null, (_, _) => ToggleMascot());
        trayMenu.Items.Add(visibilityItem);
        trayMenu.Items.Add("Tùy chỉnh MIMO", null, (_, _) => ShowSettings());
        trayMenu.Items.Add("Đưa MIMO về màn hình chính", null, (_, _) => ResetPosition());
        var expressions = new Forms.ToolStripMenuItem("Thử biểu cảm");
        foreach (var expression in ExpressionCatalog.Load(Path.Combine(AppContext.BaseDirectory, "assets", "mimo", "expressions.json")))
        {
            var key = expression.Key;
            expressions.DropDownItems.Add(expression.DisplayName, null, (_, _) => SetExpression(key));
        }
        trayMenu.Items.Add(expressions);
        trayMenu.Items.Add(new Forms.ToolStripSeparator());
        trayMenu.Items.Add("Thoát MIMO", null, (_, _) => System.Windows.Application.Current.Shutdown());
        trayMenu.Opening += (_, _) => visibilityItem.Text = mascot.IsVisible ? "Ẩn mascot" : "Hiện mascot";
        tray = new TrayIcon(trayMenu, ShowPanel);
        mascot.ContextMenu = CreateMascotMenu();
        mascot.Apply(settings);
        if (settings.MascotVisible) mascot.Show();
        SavePlacement();
        if (loadWarning is not null) tray.Notify(loadWarning);
        if (!registered) tray.Notify("Phím tắt đang được ứng dụng khác dùng. MIMO vẫn mở được từ tray; hãy chọn phím khác trong Tùy chỉnh.");
    }

    private ContextMenu CreateMascotMenu()
    {
        var menu = new ContextMenu();
        void Item(string name, Action action)
        {
            var item = new MenuItem { Header = name };
            item.Click += (_, _) => action(); menu.Items.Add(item);
        }
        Item("Mở bảng MIMO", ShowPanel);
        Item("Tùy chỉnh MIMO", ShowSettings);
        Item("Đưa về màn hình chính", ResetPosition);
        menu.Items.Add(new Separator());
        Item("Ẩn mascot", ToggleMascot);
        Item("Thoát MIMO", () => System.Windows.Application.Current.Shutdown());
        return menu;
    }

    public void ShowPanel()
    {
        if (disposed) return;
        if (settingsWindow is not null) { settingsWindow.Activate(); return; }
        if (panel is null)
        {
            var catalog = ExpressionCatalog.Load(Path.Combine(AppContext.BaseDirectory, "assets", "mimo", "expressions.json"));
            viewModel = new MainViewModel(new SqliteNoteRepository(Path.Combine(dataRoot, "mimo.db")), catalog)
            {
                SelectedExpression = catalog.First(x => x.Key == settings.ExpressionKey),
                ReducedMotion = settings.ReducedMotion
            };
            viewModel.PropertyChanged += ViewModelChanged;
            panel = new MainWindow(viewModel);
            panel.DesktopSettingsRequested += ShowSettings;
            panel.HiddenToTray += () => mascot.Avatar.Activity = AvatarActivity.Idle;
        }
        mascot.Avatar.Activity = AvatarActivity.Attentive;
        if (panel.WindowState == WindowState.Minimized) panel.WindowState = WindowState.Normal;
        _ = new WindowInteropHelper(panel).EnsureHandle();
        PositionPanel();
        panel.Show();
        PositionPanel(); // Re-read native bounds after WPF applies the destination monitor DPI.
        panel.Activate();
    }
    private void PositionPanel()
    {
        if (panel is null) return;
        var monitor = MonitorLayout.Current(mascot);
        var bounds = MonitorLayout.Bounds(panel);
        if (!bounds.IsValid) return;
        var position = Mimo.Application.Desktop.PlacementPolicy.PlacePanel(MonitorLayout.Bounds(mascot),
            monitor.WorkArea, bounds.Width, bounds.Height, 12 * monitor.Scale);
        MonitorLayout.Move(panel, position, topmost: false);
    }
    private void TogglePanel()
    {
        if (settingsWindow is not null) { settingsWindow.Activate(); return; }
        if (panel?.IsVisible == true) { panel.Hide(); mascot.Avatar.Activity = AvatarActivity.Idle; }
        else ShowPanel();
    }
    private void ToggleMascot()
    {
        if (mascot.IsVisible) mascot.Hide();
        else { mascot.Apply(settings); mascot.Show(); }
        settings = settings with { MascotVisible = mascot.IsVisible };
        Persist();
    }
    private void ResetPosition()
    {
        settings = settings with { X = null, Y = null, MonitorId = null, MascotVisible = true };
        mascot.Apply(settings); mascot.Show(); SavePlacement(); PositionPanel();
    }
    private void SetExpression(string key)
    {
        settings = settings with { ExpressionKey = key };
        mascot.Avatar.ExpressionKey = key;
        mascot.Avatar.Activity = AvatarActivity.Idle;
        if (viewModel is not null)
        {
            updatingViewModel = true;
            viewModel.SelectedExpression = viewModel.Expressions.First(x => x.Key == key);
            updatingViewModel = false;
        }
        Persist();
    }
    private void ViewModelChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (updatingViewModel || viewModel is null) return;
        if (args.PropertyName == nameof(MainViewModel.SelectedExpression))
        {
            settings = settings with { ExpressionKey = viewModel.SelectedExpression.Key };
            mascot.Avatar.ExpressionKey = settings.ExpressionKey;
            mascot.Avatar.Activity = AvatarActivity.Idle; // Explicit pose preview; not a real tool/audio state.
            Persist();
        }
        if (args.PropertyName == nameof(MainViewModel.ReducedMotion))
        {
            settings = settings with { ReducedMotion = viewModel.ReducedMotion };
            mascot.Avatar.ReducedMotion = settings.ReducedMotion; Persist();
        }
    }
    private void ShowSettings()
    {
        if (settingsWindow is not null) { settingsWindow.Activate(); return; }
        settingsWindow = new DesktopSettingsWindow(settings, ApplySettings);
        if (panel?.IsVisible == true) settingsWindow.Owner = panel;
        try { settingsWindow.ShowDialog(); }
        finally { settingsWindow = null; }
    }
    private string? ApplySettings(DesktopSettings updated)
    {
        if (!HotkeyGesture.TryParse(updated.Hotkey, out var gesture) || !hotkey.TrySet(gesture))
            return "Phím tắt này đang bận hoặc chưa hợp lệ. Phím tắt cũ vẫn được giữ; hãy chọn tổ hợp khác.";
        settings = settings with
        {
            SizeDip = updated.SizeDip,
            AlwaysOnTop = updated.AlwaysOnTop,
            ReducedMotion = updated.ReducedMotion,
            Hotkey = gesture.ToString()
        };
        mascot.Apply(settings);
        if (viewModel is not null)
        {
            updatingViewModel = true; viewModel.ReducedMotion = settings.ReducedMotion; updatingViewModel = false;
        }
        SavePlacement(); PositionPanel();
        return null;
    }
    private void SavePlacement()
    {
        if (disposed) return;
        var bounds = MonitorLayout.Bounds(mascot);
        if (!bounds.IsValid) return; // WPF may already have closed native windows before Application.OnExit.
        settings = settings with { X = bounds.X, Y = bounds.Y, MonitorId = MonitorLayout.Current(mascot).Id };
        Persist();
    }
    private void Persist()
    {
        if (!store.TrySave(settings) && store.Warning is not null) tray.Notify(store.Warning);
    }
    public void Dispose()
    {
        if (disposed) return;
        displayTimer.Stop();
        SavePlacement();
        disposed = true;
        hotkey.Dispose(); tray.Dispose(); trayMenu.Dispose();
        if (viewModel is not null) viewModel.PropertyChanged -= ViewModelChanged;
        settingsWindow?.Close();
        panel?.CloseForExit();
        mascot.Close();
    }
}
