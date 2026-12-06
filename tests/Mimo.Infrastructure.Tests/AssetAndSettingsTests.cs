using System.Text.Json;
using Mimo.Infrastructure.Avatar;
using Mimo.Infrastructure.Configuration;

namespace Mimo.Infrastructure.Tests;

public sealed class AssetAndSettingsTests
{
    [Fact]
    public void RuntimeCatalogMatchesTheApproved32ExpressionDocument()
    {
        var assets = Path.Combine(AppContext.BaseDirectory, "fixtures");
        var runtime = ExpressionCatalog.Load(Path.Combine(assets, "expressions.json"));
        var documented = ExpressionCatalog.Load(Path.Combine(assets, "documented-expressions.json"));
        Assert.Equal(32, runtime.Count);
        Assert.Equal(documented.Select(x => (x.Id, x.Key, x.Name)),
            runtime.Select(x => (x.Id, x.Key, x.Name)));
    }

    [Fact]
    public void ExampleConfigurationDoesNotEnableNetworkProviders()
    {
        var settings = DevelopmentSettings.Load(Path.Combine(AppContext.BaseDirectory, "fixtures", "providers.example.json"));
        Assert.False(settings.Local.Enabled);
        Assert.False(settings.Cloud.Enabled);
        Assert.Equal("GEMINI_API_KEY", settings.Cloud.ApiKeyEnvironmentVariable);
    }

    [Theory]
    [InlineData("https://example.com")]
    [InlineData("file:///tmp/socket")]
    public void ALocalProviderCannotPointToAnExternalServer(string url)
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, JsonSerializer.Serialize(new DevelopmentSettings(
                new(BaseUrl: url), new())));
            Assert.Throws<InvalidDataException>(() => DevelopmentSettings.Load(path));
        }
        finally { File.Delete(path); }
    }
}
