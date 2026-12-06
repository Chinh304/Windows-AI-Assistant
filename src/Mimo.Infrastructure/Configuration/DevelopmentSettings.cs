using System.Text.Json;

namespace Mimo.Infrastructure.Configuration;

public sealed record LocalProviderSettings(
    bool Enabled = false, string BaseUrl = "http://127.0.0.1:11434",
    string Model = "qwen3.5:2b", int ContextTokens = 4096);
public sealed record CloudProviderSettings(
    bool Enabled = false, string ApiKeyEnvironmentVariable = "GEMINI_API_KEY",
    string Model = "");
public sealed record DevelopmentSettings(
    LocalProviderSettings Local, CloudProviderSettings Cloud)
{
    public static DevelopmentSettings Load(string path)
    {
        var settings = JsonSerializer.Deserialize<DevelopmentSettings>(
            File.ReadAllText(path), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("Không đọc được cấu hình MIMO.");
        if (settings.Local is null || settings.Cloud is null)
            throw new InvalidDataException("Thiếu cấu hình provider.");
        if (!Uri.TryCreate(settings.Local.BaseUrl, UriKind.Absolute, out var uri) ||
            !uri.IsLoopback || uri.Scheme is not ("http" or "https"))
            throw new InvalidDataException("Provider local phải dùng địa chỉ loopback.");
        if (settings.Local.ContextTokens is < 512 or > 32768)
            throw new InvalidDataException("Context local ngoài khoảng 512–32768 token.");
        return settings;
    }
}
