using System.Security.Cryptography;
using System.Text;
using System.Windows;
using Mimo.App.Desktop;

namespace Mimo.App;

public partial class App : System.Windows.Application
{
    private DesktopCoordinator? desktop;
    private Mutex? instance;
    private bool ownsInstance;
    private SingleInstanceSignal? activation;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show("MIMO gặp lỗi. Hãy kiểm tra quyền truy cập thư mục dữ liệu rồi khởi động lại.",
                "MIMO", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true; Shutdown(1);
        };
        var root = Environment.GetEnvironmentVariable("MIMO_DATA_DIR");
        if (string.IsNullOrWhiteSpace(root))
            root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MimoAssistant");
        root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        var profileId = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(root.ToUpperInvariant())))[..24];
        instance = new Mutex(true, "Local\\MIMO.Desktop." + profileId, out ownsInstance);
        var channel = "MIMO.ShowPanel." + profileId;
        if (!ownsInstance)
        {
            if (!SingleInstanceSignal.TryActivate(channel))
                MessageBox.Show("MIMO đã chạy nhưng chưa mở lại được bảng. Hãy mở từ biểu tượng MIMO ở khay hệ thống.", "MIMO");
            Shutdown(); return;
        }
        desktop = new DesktopCoordinator(root);
        activation = new SingleInstanceSignal(channel, () =>
        {
            if (!Dispatcher.HasShutdownStarted) Dispatcher.BeginInvoke(() => desktop?.ShowPanel());
        });
        if (e.Args.Contains("--panel")) desktop.ShowPanel();
    }
    protected override void OnExit(ExitEventArgs e)
    {
        activation?.Dispose();
        desktop?.Dispose();
        if (ownsInstance) instance?.ReleaseMutex();
        instance?.Dispose();
        base.OnExit(e);
    }
}
