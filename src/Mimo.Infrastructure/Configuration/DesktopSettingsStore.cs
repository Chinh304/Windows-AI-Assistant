using System.Text.Json;
using Mimo.Application.Avatar;
using Mimo.Application.Desktop;
using Mimo.Core.Desktop;

namespace Mimo.Infrastructure.Configuration;

public sealed class DesktopSettingsStore(string path)
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private bool preserveExisting;
    public string? Warning { get; private set; }

    public DesktopSettings Load()
    {
        Warning = null;
        preserveExisting = false;
        if (!File.Exists(path)) return new();
        try
        {
            var settings = JsonSerializer.Deserialize<DesktopSettings>(File.ReadAllText(path), Options)
                ?? throw new JsonException();
            return settings with
            {
                X = settings.X is double x && double.IsFinite(x) ? x : null,
                Y = settings.Y is double y && double.IsFinite(y) ? y : null,
                SizeDip = PlacementPolicy.SafeSize(settings.SizeDip),
                Hotkey = HotkeyGesture.TryParse(settings.Hotkey, out var gesture) ? gesture.ToString() : "Ctrl+Alt+M",
                ExpressionKey = settings.ExpressionKey is not null && AvatarPoses.All.ContainsKey(settings.ExpressionKey) ? settings.ExpressionKey : "smile"
            };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            preserveExisting = true;
            Warning = "Không đọc được tùy chọn desktop. MIMO dùng mặc định; file cũ sẽ được sao lưu trước khi ghi cấu hình mới.";
            return new();
        }
    }

    public bool TrySave(DesktopSettings settings)
    {
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            File.WriteAllText(temp, JsonSerializer.Serialize(settings, Options));
            if (preserveExisting && File.Exists(path))
                File.Copy(path, path + ".invalid-" + Guid.NewGuid().ToString("N") + ".bak");
            File.Move(temp, path, overwrite: true);
            preserveExisting = false;
            Warning = null;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Warning = "Không lưu được tùy chọn desktop. Thay đổi vẫn có hiệu lực trong phiên này.";
            return false;
        }
        finally
        {
            try { if (File.Exists(temp)) File.Delete(temp); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }
}
