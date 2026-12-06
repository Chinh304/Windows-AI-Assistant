using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Mimo.Application.Avatar;
using Mimo.Core.Avatar;

namespace Mimo.App.Avatar;

public sealed class AvatarView : FrameworkElement
{
    public static readonly DependencyProperty ExpressionKeyProperty = DependencyProperty.Register(
        nameof(ExpressionKey), typeof(string), typeof(AvatarView), new FrameworkPropertyMetadata("smile", OnPoseChanged));
    public static readonly DependencyProperty ActivityProperty = DependencyProperty.Register(
        nameof(Activity), typeof(AvatarActivity), typeof(AvatarView), new FrameworkPropertyMetadata(AvatarActivity.Idle, OnPoseChanged));
    public static readonly DependencyProperty ReducedMotionProperty = DependencyProperty.Register(
        nameof(ReducedMotion), typeof(bool), typeof(AvatarView), new FrameworkPropertyMetadata(false, (d, _) => ((AvatarView)d).UpdateMotion()));
    public string ExpressionKey { get => (string)GetValue(ExpressionKeyProperty); set => SetValue(ExpressionKeyProperty, value); }
    public AvatarActivity Activity { get => (AvatarActivity)GetValue(ActivityProperty); set => SetValue(ActivityProperty, value); }
    public bool ReducedMotion { get => (bool)GetValue(ReducedMotionProperty); set => SetValue(ReducedMotionProperty, value); }

    private readonly DispatcherTimer blinkTimer = new() { Interval = TimeSpan.FromSeconds(3) };
    private Window? owner;
    private string current = "smile", previous = "smile";
    private double transition = 1, blink;
    private long transitionStart, blinkStart;
    private bool rendering;

    public AvatarView()
    {
        blinkTimer.Tick += (_, _) => { blinkStart = Stopwatch.GetTimestamp(); EnsureRendering(); };
        Loaded += (_, _) =>
        {
            owner = Window.GetWindow(this);
            if (owner is not null) owner.StateChanged += OwnerStateChanged;
            current = AvatarPoses.Resolve(ExpressionKey, Activity); previous = current;
            UpdateMotion();
        };
        Unloaded += (_, _) =>
        {
            if (owner is not null) owner.StateChanged -= OwnerStateChanged;
            owner = null; StopAnimation();
        };
        IsVisibleChanged += (_, _) => UpdateMotion();
    }
    private bool CanAnimate => IsLoaded && IsVisible && !ReducedMotion && owner?.WindowState != WindowState.Minimized;
    private void OwnerStateChanged(object? sender, EventArgs args) => UpdateMotion();
    private static void OnPoseChanged(DependencyObject d, DependencyPropertyChangedEventArgs args)
    {
        var view = (AvatarView)d; var next = AvatarPoses.Resolve(view.ExpressionKey, view.Activity);
        if (next == view.current) return;
        view.previous = view.current; view.current = next;
        if (view.CanAnimate) { view.transition = 0; view.transitionStart = Stopwatch.GetTimestamp(); view.EnsureRendering(); }
        else view.transition = 1;
        view.InvalidateVisual();
    }
    private void EnsureRendering()
    {
        if (!rendering && CanAnimate) { CompositionTarget.Rendering += RenderFrame; rendering = true; }
    }
    private void StopAnimation()
    {
        blinkTimer.Stop();
        if (rendering) { CompositionTarget.Rendering -= RenderFrame; rendering = false; }
        blink = 0; blinkStart = 0; transition = 1;
    }
    private void UpdateMotion()
    {
        StopAnimation();
        if (CanAnimate) { blinkTimer.Interval = TimeSpan.FromMilliseconds(Random.Shared.Next(2800, 4800)); blinkTimer.Start(); }
        InvalidateVisual();
    }
    private void RenderFrame(object? sender, EventArgs args)
    {
        if (!CanAnimate) { StopAnimation(); return; }
        var now = Stopwatch.GetTimestamp();
        if (transition < 1)
        {
            var t = Math.Clamp((double)(now - transitionStart) / Stopwatch.Frequency / .24, 0, 1);
            transition = t * t * (3 - 2 * t);
        }
        if (blinkStart != 0)
        {
            var t = (double)(now - blinkStart) / Stopwatch.Frequency / .2;
            if (t >= 1) { blinkStart = 0; blink = 0; blinkTimer.Interval = TimeSpan.FromMilliseconds(Random.Shared.Next(2800, 4800)); }
            else blink = Math.Sin(Math.PI * t);
        }
        InvalidateVisual();
        if (transition >= 1 && blinkStart == 0 && rendering) { CompositionTarget.Rendering -= RenderFrame; rendering = false; }
    }
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        var size = Math.Min(ActualWidth, ActualHeight); if (size <= 0) return;
        dc.PushTransform(new TranslateTransform((ActualWidth - size) / 2, (ActualHeight - size) / 2));
        dc.PushTransform(new ScaleTransform(size / 200, size / 200));
        dc.DrawDrawing(AvatarDrawing.Shell);
        if (transition < 1) { dc.PushOpacity(1 - transition); AvatarDrawing.Draw(dc, previous, blink); dc.Pop(); }
        dc.PushOpacity(transition); AvatarDrawing.Draw(dc, current, blink); dc.Pop();
        dc.Pop(); dc.Pop();
    }
}
