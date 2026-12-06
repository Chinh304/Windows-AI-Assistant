using System.Security.Cryptography;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Mimo.App.Avatar;
using Mimo.Application.Avatar;

namespace Mimo.App.Tests;

public sealed class AvatarRenderTests
{
    [Theory]
    [InlineData(96, 96)]
    [InlineData(160, 144)]
    [InlineData(256, 192)]
    public void All32PosesProduceDistinctVisiblePixelsAtSupportedSizesAndDpi(int dipSize, int dpi)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var hashes = new HashSet<string>();
                foreach (var key in AvatarPoses.All.Keys)
                {
                    var visual = new DrawingVisual();
                    using (var dc = visual.RenderOpen())
                    {
                        dc.PushTransform(new ScaleTransform(dipSize / 200.0, dipSize / 200.0));
                        dc.DrawDrawing(AvatarDrawing.Shell);
                        AvatarDrawing.Draw(dc, key);
                        dc.Pop();
                    }
                    var pixels = (int)Math.Ceiling(dipSize * dpi / 96.0);
                    var bitmap = new RenderTargetBitmap(pixels, pixels, dpi, dpi, PixelFormats.Pbgra32);
                    bitmap.Render(visual);
                    var buffer = new byte[pixels * pixels * 4];
                    bitmap.CopyPixels(buffer, pixels * 4, 0);
                    Assert.Contains(buffer, b => b != 0);
                    Assert.True(hashes.Add(Convert.ToHexString(SHA256.HashData(buffer))), $"Duplicate rendered pose: {key}");
                }
                Assert.Equal(32, hashes.Count);
            }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "WPF render thread timed out.");
        if (failure is not null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
