using System.Windows;
namespace Mimo.App;
public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show("MIMO gặp lỗi. Kiểm tra cấu hình hoặc quyền thư mục dữ liệu rồi khởi động lại.",
                "MIMO", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
            Shutdown(1);
        };
        base.OnStartup(e);
    }
}
