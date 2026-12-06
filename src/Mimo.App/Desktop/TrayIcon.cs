using System.Drawing;
using System.Drawing.Drawing2D;
using Forms = System.Windows.Forms;

namespace Mimo.App.Desktop;

internal sealed class TrayIcon : IDisposable
{
    private readonly Forms.NotifyIcon tray;
    private readonly Icon icon;
    public TrayIcon(Forms.ContextMenuStrip menu, Action open)
    {
        using var bitmap = new Bitmap(64, 64);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = new GraphicsPath();
            path.AddArc(2, 2, 26, 26, 180, 90); path.AddArc(36, 2, 26, 26, 270, 90);
            path.AddArc(36, 36, 26, 26, 0, 90); path.AddArc(2, 36, 26, 26, 90, 90); path.CloseFigure();
            using var cream = new SolidBrush(Color.FromArgb(246, 230, 199));
            graphics.FillPath(cream, path);
            using var black = new SolidBrush(Color.FromArgb(28, 29, 26));
            graphics.FillEllipse(black, 9, 9, 46, 46);
            using var gold = new Pen(Color.FromArgb(255, 199, 103), 6) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            graphics.DrawLine(gold, 24, 24, 24, 33); graphics.DrawLine(gold, 40, 24, 40, 33);
            graphics.DrawArc(gold, 25, 35, 14, 10, 10, 160);
        }
        var handle = bitmap.GetHicon();
        try { using var borrowed = Icon.FromHandle(handle); icon = (Icon)borrowed.Clone(); }
        finally { NativeMethods.DestroyIcon(handle); }
        tray = new Forms.NotifyIcon { Icon = icon, Text = "MIMO · Trợ lý desktop", ContextMenuStrip = menu, Visible = true };
        tray.MouseClick += (_, e) => { if (e.Button == Forms.MouseButtons.Left) open(); };
    }
    public void Notify(string message) => tray.ShowBalloonTip(5000, "MIMO", message, Forms.ToolTipIcon.Info);
    public void Dispose() { tray.Visible = false; tray.Dispose(); icon.Dispose(); }
}
