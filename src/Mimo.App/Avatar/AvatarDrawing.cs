using System.Windows;
using System.Windows.Media;
using Mimo.Application.Avatar;
using Mimo.Core.Avatar;

namespace Mimo.App.Avatar;

public static class AvatarDrawing
{
    private static Brush Brush(byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b)); brush.Freeze(); return brush;
    }
    private static readonly Brush Amber = Brush(255, 199, 103);
    private static readonly Brush Face = Brush(28, 29, 26);
    private static Pen Pen(Brush brush, double thickness)
    {
        var pen = new Pen(brush, thickness) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
        pen.Freeze(); return pen;
    }
    private static readonly Pen Stroke = Pen(Amber, 4.6);
    private static readonly Pen BrowStroke = Pen(Amber, 3.6);
    public static DrawingGroup Shell { get; } = CreateShell();
    private static readonly IReadOnlyDictionary<string, DrawingGroup> Faces =
        AvatarPoses.All.ToDictionary(x => x.Key, x => CreateFace(x.Value, eyes: false));
    private static readonly IReadOnlyDictionary<string, DrawingGroup> Eyes =
        AvatarPoses.All.ToDictionary(x => x.Key, x => CreateFace(x.Value, eyes: true));

    public static void Draw(DrawingContext dc, string key, double blink = 0)
    {
        if (!AvatarPoses.All.ContainsKey(key)) key = "neutral";
        dc.DrawDrawing(Faces[key]);
        var pose = AvatarPoses.All[key];
        var closed = (pose.Left.Shape is EyeShape.RestArc or EyeShape.HappyArc) && (pose.Right.Shape is EyeShape.RestArc or EyeShape.HappyArc);
        var factor = closed ? 1 : Math.Max(.035, 1 - blink);
        dc.PushTransform(new ScaleTransform(1, factor, 100, 85));
        dc.DrawDrawing(Eyes[key]);
        dc.Pop();
    }

    private static DrawingGroup CreateShell()
    {
        var group = new DrawingGroup();
        using (var dc = group.Open())
        {
            dc.DrawRoundedRectangle(Brush(218, 220, 208), null, new Rect(7, 11, 186, 184), 48, 48);
            var rim = new LinearGradientBrush(Color.FromRgb(255, 252, 239), Color.FromRgb(211, 192, 164), 90); rim.Freeze();
            dc.DrawRoundedRectangle(rim, Pen(Brush(240, 229, 208), 1), new Rect(5, 4, 190, 188), 49, 49);
            dc.DrawRoundedRectangle(Brush(174, 157, 131), null, new Rect(19, 18, 162, 160), 37, 37);
            var panel = new LinearGradientBrush(Color.FromRgb(43, 44, 38), Color.FromRgb(19, 21, 18), 75); panel.Freeze();
            dc.DrawRoundedRectangle(panel, null, new Rect(21, 20, 158, 156), 35, 35);
        }
        group.Freeze(); return group;
    }

    private static DrawingGroup CreateFace(AvatarPose pose, bool eyes)
    {
        var group = new DrawingGroup();
        using (var dc = group.Open())
        {
            if (eyes) { DrawEye(dc, pose.Left, 70, false); DrawEye(dc, pose.Right, 130, true); }
            else
            {
                dc.PushOpacity(pose.Cheek);
                var cheek = Pen(Brush(197, 138, 63), 3.8);
                foreach (var x in new[] { 42, 49, 148, 155 }) dc.DrawLine(cheek, new Point(x, 120), new Point(x - 3, 126));
                dc.Pop();
                if (pose.LeftBrow != 0) DrawBrow(dc, 70, pose.LeftBrow);
                if (pose.RightBrow != 0) DrawBrow(dc, 130, pose.RightBrow);
                DrawMouth(dc, pose.Mouth);
                if (pose.Checkmark) StrokePath(dc, c => { c.BeginFigure(new Point(145, 142), false, false); c.LineTo(new Point(151, 148), true, false); c.LineTo(new Point(162, 136), true, false); });
            }
        }
        group.Freeze(); return group;
    }

    private static void StrokePath(DrawingContext dc, Action<StreamGeometryContext> build, bool fill = false, Pen? stroke = null)
    {
        var geometry = new StreamGeometry();
        using (var c = geometry.Open()) build(c);
        geometry.Freeze();
        dc.DrawGeometry(fill ? Amber : null, fill ? null : stroke ?? Stroke, geometry);
    }
    private static void DrawBrow(DrawingContext dc, double x, double tilt)
        => StrokePath(dc, c => { c.BeginFigure(new Point(x - 11, 60 - tilt / 2), false, false); c.QuadraticBezierTo(new Point(x, 55), new Point(x + 11, 60 + tilt / 2), true, false); }, stroke: BrowStroke);

    private static void DrawEye(DrawingContext dc, EyePose eye, double x, bool right)
    {
        var w = eye.Width; var h = eye.Height; var y = 85 + eye.OffsetY;
        var rect = new Rect(x - w / 2, y - h / 2, w, h);
        switch (eye.Shape)
        {
            case EyeShape.Pill:
            case EyeShape.Narrow:
                dc.DrawRoundedRectangle(Amber, null, rect, w / 2, w / 2); break;
            case EyeShape.Round:
                dc.DrawEllipse(Amber, null, new Point(x, y), w / 2, h / 2);
                dc.DrawEllipse(Face, null, new Point(x + eye.GazeX, y + eye.GazeY), w * .18, h * .18); break;
            case EyeShape.HappyArc:
            case EyeShape.RestArc:
                StrokePath(dc, c => { c.BeginFigure(new Point(x - w / 2, y), false, false); c.QuadraticBezierTo(new Point(x, y + (eye.Shape == EyeShape.HappyArc ? -h : h)), new Point(x + w / 2, y), true, false); }); break;
            case EyeShape.Chevron:
                var sign = right ? -1 : 1;
                StrokePath(dc, c => { c.BeginFigure(new Point(x - sign * w / 2, y - h / 2), false, false); c.LineTo(new Point(x + sign * w / 2, y), true, false); c.LineTo(new Point(x - sign * w / 2, y + h / 2), true, false); }); break;
            case EyeShape.Cross:
                dc.DrawLine(Stroke, new Point(rect.Left, rect.Top), new Point(rect.Right, rect.Bottom));
                dc.DrawLine(Stroke, new Point(rect.Right, rect.Top), new Point(rect.Left, rect.Bottom)); break;
            case EyeShape.Dots:
                foreach (var offset in new[] { -w / 2, 0, w / 2 }) dc.DrawEllipse(Amber, null, new Point(x + offset, y), h / 2, h / 2); break;
            case EyeShape.Segments:
                dc.PushOpacity(.65);
                dc.DrawRoundedRectangle(Amber, null, new Rect(rect.Left, rect.Top, w, h * .4), 5, 5);
                dc.DrawRoundedRectangle(Amber, null, new Rect(rect.Left, y + h * .1, w, h * .4), 5, 5);
                dc.Pop(); break;
            case EyeShape.HalfLid:
            case EyeShape.Droop:
                StrokePath(dc, c =>
                {
                    c.BeginFigure(new Point(rect.Left, rect.Top), true, true);
                    if (eye.Shape == EyeShape.Droop) c.QuadraticBezierTo(new Point(x, y), new Point(rect.Right, rect.Top), true, false);
                    else c.LineTo(new Point(rect.Right, rect.Top), true, false);
                    c.QuadraticBezierTo(new Point(x, rect.Bottom + h / 2), new Point(rect.Left, rect.Top), true, false);
                }, true); break;
            case EyeShape.Heart:
                StrokePath(dc, c =>
                {
                    c.BeginFigure(new Point(x, rect.Bottom), true, true);
                    c.BezierTo(new Point(x - w, y), new Point(x - w / 3, rect.Top - h / 2), new Point(x, rect.Top + h / 5), true, false);
                    c.BezierTo(new Point(x + w / 3, rect.Top - h / 2), new Point(x + w, y), new Point(x, rect.Bottom), true, false);
                }, true); break;
            case EyeShape.Star:
                StrokePath(dc, c =>
                {
                    c.BeginFigure(new Point(x, rect.Top), true, true);
                    foreach (var point in new[] { new Point(x + w * .18, y - h * .15), new Point(rect.Right, y), new Point(x + w * .18, y + h * .15), new Point(x, rect.Bottom), new Point(x - w * .18, y + h * .15), new Point(rect.Left, y), new Point(x - w * .18, y - h * .15) }) c.LineTo(point, true, false);
                }, true); break;
        }
    }

    private static void DrawMouth(DrawingContext dc, MouthPose mouth)
    {
        var x = 100 + mouth.OffsetX; var y = 123.0; var w = mouth.Width; var h = mouth.Height;
        switch (mouth.Shape)
        {
            case MouthShape.Flat: dc.DrawLine(Stroke, new Point(x - w / 2, y), new Point(x + w / 2, y)); break;
            case MouthShape.Smile:
                StrokePath(dc, c => { c.BeginFigure(new Point(x - w / 2, y), false, false); c.QuadraticBezierTo(new Point(x, y + 2 * h), new Point(x + w / 2, y), true, false); }); break;
            case MouthShape.Slant: dc.DrawLine(Stroke, new Point(x - w / 2, y + h / 2), new Point(x + w / 2, y - h / 2)); break;
            case MouthShape.Smirk:
                StrokePath(dc, c => { c.BeginFigure(new Point(x - w / 2, y + h / 2), false, false); c.QuadraticBezierTo(new Point(x, y + h), new Point(x + w / 2, y - h / 2), true, false); }); break;
            case MouthShape.Wave:
                StrokePath(dc, c => { c.BeginFigure(new Point(x - w / 2, y), false, false); c.QuadraticBezierTo(new Point(x - w / 4, y - 2 * h), new Point(x, y), true, false); c.QuadraticBezierTo(new Point(x + w / 4, y + 2 * h), new Point(x + w / 2, y), true, false); }); break;
            case MouthShape.Oval: dc.DrawEllipse(Amber, null, new Point(x, y + 3), w / 2, h / 2); break;
            case MouthShape.OpenSmile:
                StrokePath(dc, c => { c.BeginFigure(new Point(x - w / 2, y - 3), true, true); c.LineTo(new Point(x + w / 2, y - 3), true, false); c.QuadraticBezierTo(new Point(x + w / 2, y + h), new Point(x, y + h), true, false); c.QuadraticBezierTo(new Point(x - w / 2, y + h), new Point(x - w / 2, y - 3), true, false); }, true); break;
            case MouthShape.Tongue:
                StrokePath(dc, c => { c.BeginFigure(new Point(x - w / 2, y), false, false); c.QuadraticBezierTo(new Point(x, y + 8), new Point(x + w / 2, y), true, false); });
                dc.DrawRoundedRectangle(Amber, null, new Rect(x - 4, y + 3, 8, h), 4, 4); break;
        }
    }
}
