using Mimo.Application.Avatar;
using Mimo.Application.Desktop;
using Mimo.Core.Avatar;
using Mimo.Core.Desktop;

namespace Mimo.Application.Tests;

public sealed class DesktopTests
{
    [Theory]
    [InlineData(1, 160)]
    [InlineData(1.5, 240)]
    [InlineData(2, 320)]
    public void RestoreUsesPhysicalPixelsAndDipSize(double scale, double pixels)
    {
        var area = new PixelRect(-2560, -300, 2560, 1440);
        var rect = PlacementPolicy.Restore(new(MonitorId: "left"), [new("left", area, scale)]);
        Assert.Equal(pixels, rect.Width);
        Assert.Equal(pixels, rect.Height);
        Assert.Equal(area.Right - pixels - 24 * scale, rect.X);
        Assert.Equal(area.Bottom - pixels - 24 * scale, rect.Y);
    }

    [Fact]
    public void RemovedMonitorAndOffscreenSavedPositionRecoverInsidePrimaryWorkArea()
    {
        var area = new PixelRect(0, 0, 1920, 1040);
        var rect = PlacementPolicy.Restore(new(X: -2100, Y: 2000, MonitorId: "removed"), [new("primary", area)]);
        Assert.Equal(new PixelRect(0, 880, 160, 160), rect);
    }

    [Fact]
    public void ADraggedPositionWithoutMonitorIdFindsTheNegativeOriginMonitor()
    {
        var rect = PlacementPolicy.Restore(new(X: -500, Y: 60),
            [new("primary", new(0, 0, 1920, 1040)), new("left", new(-1920, 0, 1920, 1040), 1.5)]);
        Assert.Equal(new PixelRect(-500, 60, 240, 240), rect);
    }

    [Fact]
    public void OversizedPanelFitsSmallWorkArea()
    {
        var area = new PixelRect(-800, 40, 800, 560);
        var rect = PlacementPolicy.PlacePanel(new(-790, 60, 160, 160), area, 1080, 790, 12);
        Assert.Equal(area, rect);
    }

    [Fact]
    public void InvalidSavedNumbersRecoverButInvalidMonitorDataIsRejected()
    {
        var area = new PixelRect(0, 0, 1920, 1040);
        var rect = PlacementPolicy.Restore(new(X: double.NaN, Y: double.PositiveInfinity, SizeDip: double.NaN), [new("primary", area)]);
        Assert.Equal(new PixelRect(1736, 856, 160, 160), rect);
        Assert.Throws<ArgumentException>(() => PlacementPolicy.Restore(new(), []));
        Assert.Throws<ArgumentException>(() => PlacementPolicy.Restore(new(), [new("bad", area, 0)]));
    }

    [Theory]
    [InlineData("alt + control + m", "Ctrl+Alt+M")]
    [InlineData("Shift+Ctrl+z", "Ctrl+Shift+Z")]
    [InlineData("ALT+SHIFT+CTRL+A", "Ctrl+Alt+Shift+A")]
    public void HotkeyIsCanonical(string input, string expected)
    {
        Assert.True(HotkeyGesture.TryParse(input, out var gesture));
        Assert.Equal(expected, gesture.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("M")]
    [InlineData("Ctrl")]
    [InlineData("Ctrl+Ctrl+M")]
    [InlineData("Ctrl++M")]
    [InlineData("Ctrl+M+Z")]
    [InlineData("Win+M")]
    [InlineData("Ctrl+F1")]
    public void InvalidOrUnsupportedHotkeyIsRejected(string? input)
        => Assert.False(HotkeyGesture.TryParse(input, out _));

    [Fact]
    public void EveryCatalogPoseHasDistinctParameters()
    {
        Assert.Equal(32, AvatarPoses.All.Count);
        Assert.Equal(32, AvatarPoses.All.Values.Distinct().Count());
    }

    [Fact]
    public void ActualActivityOverridesMoodAndIdleRestoresMood()
    {
        Assert.Equal("speaking", AvatarPoses.Resolve("sad", AvatarActivity.Speaking));
        Assert.Equal("explaining", AvatarPoses.Resolve("smile", AvatarActivity.StreamingText));
        Assert.Equal("sad", AvatarPoses.Resolve("sad", AvatarActivity.Idle));
        Assert.Equal("neutral", AvatarPoses.Resolve("missing", AvatarActivity.Idle));
        foreach (var state in Enum.GetValues<AvatarActivity>())
            Assert.Contains(AvatarPoses.Resolve("smile", state), AvatarPoses.All.Keys);
    }
}
