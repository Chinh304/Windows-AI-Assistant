using System.IO;
using System.Windows;
using Mimo.App.ViewModels;
using Mimo.Infrastructure.Avatar;
using Mimo.Infrastructure.Configuration;
using Mimo.Infrastructure.Storage;
namespace Mimo.App;
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var root = AppContext.BaseDirectory;
        _ = DevelopmentSettings.Load(Path.Combine(root, "config", "providers.example.json"));
        var catalog = ExpressionCatalog.Load(Path.Combine(root, "assets", "mimo", "expressions.json"));
        var dataRoot = Environment.GetEnvironmentVariable("MIMO_DATA_DIR");
        if (string.IsNullOrWhiteSpace(dataRoot))
            dataRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MimoAssistant");
        DataContext = new MainViewModel(new SqliteNoteRepository(Path.Combine(dataRoot, "mimo.db")), catalog);
    }
}
