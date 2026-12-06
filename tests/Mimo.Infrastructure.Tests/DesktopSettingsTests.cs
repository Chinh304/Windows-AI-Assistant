using Mimo.Application.Avatar;
using Mimo.Core.Desktop;
using Mimo.Infrastructure.Avatar;
using Mimo.Infrastructure.Configuration;

namespace Mimo.Infrastructure.Tests;

public sealed class DesktopSettingsTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "mimo-tests", Guid.NewGuid().ToString("N"));
    private string SettingsPath => Path.Combine(root, "desktop.json");

    [Fact]
    public void AllDesktopPreferencesSurviveReopening()
    {
        var settings = new DesktopSettings(-500, 100, 224, "left", false, true, "Ctrl+Shift+Z", "playful", false);
        Assert.True(new DesktopSettingsStore(SettingsPath).TrySave(settings));
        Assert.Equal(settings, new DesktopSettingsStore(SettingsPath).Load());
        Assert.Empty(Directory.GetFiles(root, "*.tmp"));
    }

    [Fact]
    public void InvalidConfigurationIsBackedUpBeforeRecoveryWrite()
    {
        Directory.CreateDirectory(root);
        File.WriteAllText(SettingsPath, "{ damaged original");
        var store = new DesktopSettingsStore(SettingsPath);
        Assert.Equal(new DesktopSettings(), store.Load());
        Assert.NotNull(store.Warning);
        Assert.Equal("{ damaged original", File.ReadAllText(SettingsPath));
        Assert.True(store.TrySave(new()));
        Assert.Equal("{ damaged original", File.ReadAllText(Assert.Single(Directory.GetFiles(root, "*.bak"))));
        Assert.Equal(new DesktopSettings(), new DesktopSettingsStore(SettingsPath).Load());
    }

    [Fact]
    public void OutOfRangeAndUnknownPreferencesAreSanitized()
    {
        Directory.CreateDirectory(root);
        File.WriteAllText(SettingsPath, """{"SizeDip":9999,"Hotkey":"Win+M","ExpressionKey":"unknown"}""");
        var settings = new DesktopSettingsStore(SettingsPath).Load();
        Assert.Equal(256, settings.SizeDip);
        Assert.Equal("Ctrl+Alt+M", settings.Hotkey);
        Assert.Equal("smile", settings.ExpressionKey);
    }

    [Fact]
    public void UnwritableDestinationReportsFailureAndDoesNotLeaveTempFiles()
    {
        Directory.CreateDirectory(SettingsPath); // A directory cannot be replaced with the settings file.
        var store = new DesktopSettingsStore(SettingsPath);
        Assert.False(store.TrySave(new()));
        Assert.NotNull(store.Warning);
        Assert.True(Directory.Exists(SettingsPath));
        Assert.Empty(Directory.GetFiles(root, "*.tmp"));
    }

    [Fact]
    public void RendererPoseKeysExactlyMatchTheApprovedCatalog()
    {
        var catalog = ExpressionCatalog.Load(Path.Combine(AppContext.BaseDirectory, "fixtures", "expressions.json"));
        Assert.Equal(catalog.Select(x => x.Key).Order(), AvatarPoses.All.Keys.Order());
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
    }
}
