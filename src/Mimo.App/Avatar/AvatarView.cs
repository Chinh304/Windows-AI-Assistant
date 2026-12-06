using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace Mimo.App.Avatar;

/// <summary>Vector pose sketches, not the final character rig.</summary>
public sealed class AvatarView : FrameworkElement
{
    public static readonly DependencyProperty ExpressionKeyProperty = DependencyProperty.Register(
        nameof(ExpressionKey), typeof(string), typeof(AvatarView),
        new FrameworkPropertyMetadata("smile", FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty ReducedMotionProperty = DependencyProperty.Register(
        nameof(ReducedMotion), typeof(bool), typeof(AvatarView),
        new FrameworkPropertyMetadata(false, (d, _) => ((AvatarView)d).UpdateMotion()));
    private static readonly Brush Amber = new SolidColorBrush(Color.FromRgb(255, 200, 104));
    private static readonly Pen Line = new(Amber, 5) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
    private readonly DispatcherTimer timer = new();
    private bool blinking;
    public string ExpressionKey { get => (string)GetValue(ExpressionKeyProperty); set => SetValue(ExpressionKeyProperty, value); }
    public bool ReducedMotion { get => (bool)GetValue(ReducedMotionProperty); set => SetValue(ReducedMotionProperty, value); }

    public AvatarView()
    {
        timer.Interval = TimeSpan.FromSeconds(3);
        timer.Tick += (_, _) =>
        {
            blinking = !blinking;
            timer.Interval = TimeSpan.FromMilliseconds(blinking ? 110 : Random.Shared.Next(2600, 4800));
            InvalidateVisual();
        };
        Loaded += (_, _) => UpdateMotion();
        Unloaded += (_, _) => timer.Stop();
        IsVisibleChanged += (_, _) => UpdateMotion();
    }
    private void UpdateMotion()
    {
        timer.Stop(); blinking = false;
        if (IsLoaded && IsVisible && !ReducedMotion) timer.Start();
        InvalidateVisual();
    }
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        var size = Math.Min(ActualWidth, ActualHeight);
        if (size <= 0) return;
        dc.PushTransform(new TranslateTransform((ActualWidth - size) / 2, (ActualHeight - size) / 2));
        dc.PushTransform(new ScaleTransform(size / 200, size / 200));
        dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(22, 30, 45, 33)), null, new Rect(8, 13, 184, 182), 49, 49);
        dc.DrawRoundedRectangle(new LinearGradientBrush(Color.FromRgb(255, 250, 232), Color.FromRgb(214, 197, 171), 90), null, new Rect(5, 4, 190, 188), 49, 49);
        dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromRgb(28, 29, 26)), null, new Rect(20, 19, 160, 158), 36, 36);
        var cheek = new Pen(new SolidColorBrush(Color.FromRgb(139, 96, 43)), 4) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        foreach (var x in new[] { 42, 49, 148, 155 }) dc.DrawLine(cheek, new Point(x, 120), new Point(x - 3, 126));
        DrawEyes(dc); DrawMouth(dc);
        if (ExpressionKey == "success") Path(dc, "M 143,145 L 149,151 L 160,138");
        dc.Pop(); dc.Pop();
    }
    private static void Path(DrawingContext dc, string data, bool fill = false)
        => dc.DrawGeometry(fill ? Amber : null, fill ? null : Line, Geometry.Parse(data));
    private static void Pill(DrawingContext dc, double x, double y = 72, double w = 14, double h = 29)
        => dc.DrawRoundedRectangle(Amber, null, new Rect(x, y, w, h), 7, 7);
    private static void Arcs(DrawingContext dc, bool happy = true)
    {
        Path(dc, happy ? "M 60,88 Q 70,70 80,88" : "M 60,84 Q 70,96 80,84");
        Path(dc, happy ? "M 120,88 Q 130,70 140,88" : "M 120,84 Q 130,96 140,84");
    }
    private void DrawEyes(DrawingContext dc)
    {
        if (blinking) { Arcs(dc, false); return; }
        switch (ExpressionKey)
        {
            case "happy": case "empathetic": case "success": Arcs(dc); break;
            case "asleep": case "grateful": case "yawning": case "sad": Arcs(dc, false); break;
            case "laugh": Path(dc, "M 61,74 L 77,84 L 61,94 M 139,74 L 123,84 L 139,94"); break;
            case "error": Path(dc, "M 61,75 L 77,93 M 77,75 L 61,93 M 123,75 L 139,93 M 139,75 L 123,93"); break;
            case "processing":
                foreach (var x in new[] { 58, 70, 82, 118, 130, 142 }) dc.DrawEllipse(Amber, null, new Point(x, 85), 3, 3);
                break;
            case "affectionate":
                Path(dc, "M 70,100 C 40,80 62,62 70,77 C 82,60 99,82 70,100 Z", true);
                Path(dc, "M 130,100 C 100,80 122,62 130,77 C 142,60 159,82 130,100 Z", true); break;
            case "excited":
                foreach (var x in new[] { 70, 130 })
                    Path(dc, $"M {x},67 L {x+5},80 L {x+17},85 L {x+5},90 L {x},104 L {x-5},90 L {x-17},85 L {x-5},80 Z", true);
                break;
            case "surprised":
                dc.DrawEllipse(Amber, null, new Point(70, 86), 13, 17);
                dc.DrawEllipse(Amber, null, new Point(130, 86), 13, 17); break;
            case "curious": case "thinking":
                Pill(dc, 60, 66, 16, 23); Pill(dc, 120, 66, 16, 23);
                Path(dc, "M 120,55 Q 130,49 141,57"); break;
            case "confused": Pill(dc, 63, 69); Pill(dc, 123, 80, 14, 21); Path(dc, "M 120,61 Q 131,53 142,64"); break;
            case "wink": case "playful": Pill(dc, 63); Path(dc, "M 121,86 Q 131,74 141,86"); break;
            case "waking": Pill(dc, 63, 83, 18, 10); Path(dc, "M 121,86 Q 131,78 141,86"); break;
            case "sleepy": case "bored": case "embarrassed": case "proud":
                Pill(dc, 60, 85, 22, 9); Pill(dc, 120, 85, 22, 9);
                if (ExpressionKey == "proud") Path(dc, "M 60,65 Q 70,59 80,65 M 120,65 Q 130,59 140,65");
                break;
            case "focused": Pill(dc, 60, 84, 22, 7); Pill(dc, 120, 84, 22, 7); break;
            case "disconnected":
                Pill(dc, 63, 72, 14, 10); Pill(dc, 63, 88, 14, 10); Pill(dc, 123, 72, 14, 10); Pill(dc, 123, 88, 14, 10); break;
            default: Pill(dc, 63); Pill(dc, 123); break;
        }
        if (ExpressionKey is "empathetic" or "worried") Path(dc, "M 58,63 Q 70,65 79,57 M 121,57 Q 130,65 142,63");
        if (ExpressionKey == "determined") Path(dc, "M 59,60 L 80,69 M 120,69 L 141,60");
        if (ExpressionKey == "explaining") Path(dc, "M 121,60 Q 132,55 142,63");
    }
    private void DrawMouth(DrawingContext dc)
    {
        switch (ExpressionKey)
        {
            case "neutral": case "attentive": case "processing": case "disconnected": case "focused": case "sleepy": case "bored":
                Path(dc, "M 92,122 L 108,122"); break;
            case "confused": Path(dc, "M 88,124 Q 94,116 100,124 Q 106,132 112,124"); break;
            case "sad": case "error": Path(dc, "M 88,127 Q 100,112 112,127"); break;
            case "worried": case "thinking": Path(dc, "M 93,125 L 107,119"); break;
            case "surprised": case "speaking": case "yawning":
                dc.DrawEllipse(Amber, null, new Point(100, 125), ExpressionKey == "yawning" ? 12 : 7, ExpressionKey == "yawning" ? 18 : 10); break;
            case "laugh": case "excited": case "explaining":
                Path(dc, "M 86,119 L 114,119 Q 113,140 100,140 Q 87,140 86,119 Z", true); break;
            case "playful":
                Path(dc, "M 88,120 Q 100,130 112,120");
                dc.DrawRoundedRectangle(Amber, null, new Rect(96, 124, 8, 12), 4, 4); break;
            case "proud": Path(dc, "M 89,126 Q 103,130 113,116"); break;
            default: Path(dc, "M 88,120 Q 100,132 112,120"); break;
        }
    }
}
