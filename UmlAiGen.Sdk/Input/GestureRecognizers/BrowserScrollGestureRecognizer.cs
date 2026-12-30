using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.GestureRecognizers;

namespace UmlAiGen.Sdk.Input.GestureRecognizers;

public class BrowserScrollGestureRecognizer : GestureRecognizer
{
    private const double InertialScrollSpeedEnd = 28;
    private const double InertialResistance = 0.74;
    private const double MaxFlingPixelsPerSecond = 6800;
    private const double MinFlingPixelsPerSecond = 110;
    private const double FlingBoost = 1.4;

    private const int DefaultScrollStartDistance = 5;

    private bool _scrolling;
    private Point _trackedRootPoint;
    private IPointer? _tracking;
    private Stopwatch? _stopWatch;
    private int _gestureId;
    private Point _pointerPressedPoint;

    private Vector? _inertia;
    private TimeSpan _lastTime;
    private TimeSpan _inertiaStartTime;
    private int _currentInertiaGestureId;
    private Vector _delta;

    private readonly Stopwatch _sampleWatch = new();
    private readonly List<(double T, Vector Delta)> _samples = [];
    private TimeSpan _lastMoveAt;

    private static readonly DirectProperty<BrowserScrollGestureRecognizer, bool> CanHorizontallyScrollProperty =
        AvaloniaProperty.RegisterDirect<BrowserScrollGestureRecognizer, bool>(nameof(CanHorizontallyScroll),
            o => o.CanHorizontallyScroll, (o, v) => o.CanHorizontallyScroll = v);

    private static readonly DirectProperty<BrowserScrollGestureRecognizer, bool> CanVerticallyScrollProperty =
        AvaloniaProperty.RegisterDirect<BrowserScrollGestureRecognizer, bool>(nameof(CanVerticallyScroll),
            o => o.CanVerticallyScroll, (o, v) => o.CanVerticallyScroll = v);

    private static readonly DirectProperty<BrowserScrollGestureRecognizer, bool> IsScrollInertiaEnabledProperty =
        AvaloniaProperty.RegisterDirect<BrowserScrollGestureRecognizer, bool>(nameof(IsScrollInertiaEnabled),
            o => o.IsScrollInertiaEnabled, (o, v) => o.IsScrollInertiaEnabled = v);

    private static readonly DirectProperty<BrowserScrollGestureRecognizer, int> ScrollStartDistanceProperty =
        AvaloniaProperty.RegisterDirect<BrowserScrollGestureRecognizer, int>(nameof(ScrollStartDistance),
            o => o.ScrollStartDistance, (o, v) => o.ScrollStartDistance = v,
            unsetValue: DefaultScrollStartDistance);

    private static readonly DirectProperty<BrowserScrollGestureRecognizer, Vector?> OffsetProperty =
        AvaloniaProperty.RegisterDirect<BrowserScrollGestureRecognizer, Vector?>(nameof(Offset),
            o => o.Offset, (o, v) => o.Offset = v,
            unsetValue: null);

    private static readonly DirectProperty<BrowserScrollGestureRecognizer, Size?> ExtentProperty =
        AvaloniaProperty.RegisterDirect<BrowserScrollGestureRecognizer, Size?>(nameof(Extent),
            o => o.Extent, (o, v) => o.Extent = v,
            unsetValue: null);

    private static readonly DirectProperty<BrowserScrollGestureRecognizer, Size?> ViewportProperty =
        AvaloniaProperty.RegisterDirect<BrowserScrollGestureRecognizer, Size?>(nameof(Viewport),
            o => o.Viewport, (o, v) => o.Viewport = v,
            unsetValue: null);

    public bool CanHorizontallyScroll
    {
        get;
        set => SetAndRaise(CanHorizontallyScrollProperty, ref field, value);
    }

    public bool CanVerticallyScroll
    {
        get;
        set => SetAndRaise(CanVerticallyScrollProperty, ref field, value);
    }

    public bool IsScrollInertiaEnabled
    {
        get;
        set => SetAndRaise(IsScrollInertiaEnabledProperty, ref field, value);
    }

    // Must keep default 5: field-keyword `get;` starts at 0, which treats every tap as scroll
    // and swallows Button clicks (PointerReleased Handled) inside PooledItemsPresenter.
    public int ScrollStartDistance
    {
        get;
        set => SetAndRaise(ScrollStartDistanceProperty, ref field, value);
    } = DefaultScrollStartDistance;

    public Size? Extent
    {
        get;
        private set => SetAndRaise(ExtentProperty, ref field, value);
    }

    public Vector? Offset
    {
        get;
        private set => SetAndRaise(OffsetProperty, ref field, value);
    }

    public Size? Viewport
    {
        get;
        private set => SetAndRaise(ViewportProperty, ref field, value);
    }

    protected override void PointerPressed(PointerPressedEventArgs e)
    {
        var point = e.GetCurrentPoint(null);

        if (e.Pointer.Type is not (PointerType.Touch or PointerType.Pen))
            return;

        if (!point.Properties.IsLeftButtonPressed)
            return;

        EndGesture();
        _tracking = e.Pointer;
        _inertia = null;
        _gestureId = ScrollGestureEventArgs.GetNextFreeId();
        _trackedRootPoint = _pointerPressedPoint = point.Position;
        _delta = default;
        _samples.Clear();
        _sampleWatch.Restart();
        _lastMoveAt = TimeSpan.Zero;
        _samples.Add((0, default));
    }

    protected override void PointerMoved(PointerEventArgs e)
    {
        if (e.Pointer != _tracking)
            return;

        var rootPoint = e.GetPosition(null);
        if (!_scrolling)
        {
            if (CanVerticallyScroll)
            {
                var delta = _trackedRootPoint.Y - rootPoint.Y;

                if (Offset?.Y == 0 && delta < 0)
                    return;

                if (Offset?.Y + Viewport?.Height - Extent?.Height == 0 && delta > 0)
                    return;

                if (Math.Abs(delta) > ScrollStartDistance)
                    _scrolling = true;
            }

            if (CanHorizontallyScroll)
            {
                var delta = _trackedRootPoint.X - rootPoint.X;

                if (Offset?.X == 0 && delta < 0)
                    return;

                if (Offset?.X + Viewport?.Width - Extent?.Width == 0 && delta > 0)
                    return;

                if (Math.Abs(delta) > ScrollStartDistance)
                    _scrolling = true;
            }

            if (_scrolling)
            {
                _trackedRootPoint = new Point(
                    _trackedRootPoint.X -
                    (_trackedRootPoint.X >= rootPoint.X ? ScrollStartDistance : -ScrollStartDistance),
                    _trackedRootPoint.Y -
                    (_trackedRootPoint.Y >= rootPoint.Y ? ScrollStartDistance : -ScrollStartDistance));
            }
        }

        if (!_scrolling)
            return;

        var vector = _trackedRootPoint - rootPoint;

        var oldDelta = _delta;
        _delta = _pointerPressedPoint - rootPoint;

        if (oldDelta == _delta)
            return;

        var t = _sampleWatch.Elapsed.TotalSeconds;
        _samples.Add((t, _delta));
        TrimSamples(t);
        _lastMoveAt = _sampleWatch.Elapsed;

        var scrollEventArgs = new ScrollGestureEventArgs(_gestureId, vector);
        Target!.RaiseEvent(scrollEventArgs);
        _trackedRootPoint = rootPoint;
        e.Handled = scrollEventArgs.Handled;
        if (e.Handled)
            Capture(e.Pointer);
    }

    protected override void PointerCaptureLost(IPointer pointer)
    {
        if (pointer == _tracking)
            EndGesture();
    }

    private void EndGesture()
    {
        _tracking = null;
        if (!_scrolling)
            return;

        _stopWatch?.Stop();
        _stopWatch = null;
        _inertia = null;
        _delta = default;
        _scrolling = false;
        _samples.Clear();
        Target!.RaiseEvent(new ScrollGestureEndedEventArgs(_gestureId));
        _gestureId = 0;
    }

    protected override void PointerReleased(PointerReleasedEventArgs e)
    {
        if (e.Pointer != _tracking || !_scrolling)
            return;

        var velocity = ClampVelocity(EstimateVelocity() * FlingBoost);
        _inertia = velocity;

        e.Handled = true;
        var stale = (_sampleWatch.Elapsed - _lastMoveAt).TotalMilliseconds > 200;
        if (velocity == Vector.Zero
            || !IsScrollInertiaEnabled
            || stale)
        {
            EndGesture();
        }
        else
        {
            _tracking = null;
            _stopWatch = Stopwatch.StartNew();
            _lastTime = _stopWatch.Elapsed;
            _inertiaStartTime = _lastTime;
            _currentInertiaGestureId = _gestureId;
            RequestInertiaFrame();
        }
    }

    private void OnAnimationRequested(TimeSpan _)
    {
        if (_gestureId != _currentInertiaGestureId || _stopWatch is null || _inertia is not { } inertia)
            return;

        var timeSpan = _stopWatch.Elapsed;
        var elapsedSinceLastTick = timeSpan - _lastTime;
        _lastTime = timeSpan;
        var dt = elapsedSinceLastTick.TotalSeconds;
        if (dt is <= 0 or > 0.1)
            dt = 1.0 / 60.0;

        var speed = inertia * Math.Pow(InertialResistance, (_lastTime - _inertiaStartTime).TotalSeconds);
        var distance = speed * dt;
        var scrollGestureEventArgs = new ScrollGestureEventArgs(_gestureId, distance);
        Target!.RaiseEvent(scrollGestureEventArgs);

        if (!scrollGestureEventArgs.Handled || scrollGestureEventArgs.ShouldEndScrollGesture)
        {
            EndGesture();
            return;
        }

        var slow =
            (!CanHorizontallyScroll || Math.Abs(speed.X) <= InertialScrollSpeedEnd) &&
            (!CanVerticallyScroll || Math.Abs(speed.Y) <= InertialScrollSpeedEnd);

        if (slow)
        {
            EndGesture();
            return;
        }

        RequestInertiaFrame();
    }

    private void RequestInertiaFrame()
    {
        if (Target is not Visual visual)
            return;

        TopLevel.GetTopLevel(visual)?.RequestAnimationFrame(OnAnimationRequested);
    }

    private void TrimSamples(double now)
    {
        while (_samples.Count > 2 && now - _samples[0].T > 0.09)
            _samples.RemoveAt(0);
        while (_samples.Count > 10)
            _samples.RemoveAt(0);
    }

    private Vector EstimateVelocity()
    {
        if (_samples.Count < 2)
            return default;

        var first = _samples[0];
        var last = _samples[^1];
        var dt = last.T - first.T;
        if (dt < 0.006)
            return default;

        var windowStart = last.T - 0.055;
        var start = first;
        for (var i = _samples.Count - 2; i >= 0; i--)
        {
            if (_samples[i].T <= windowStart)
            {
                start = _samples[i];
                break;
            }

            start = _samples[i];
        }

        dt = last.T - start.T;
        if (dt < 0.006)
            return default;

        var d = last.Delta - start.Delta;
        return new Vector(d.X / dt, d.Y / dt);
    }

    private static Vector ClampVelocity(Vector v) =>
        new(ClampAxis(v.X), ClampAxis(v.Y));

    private static double ClampAxis(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
            return 0;
        if (Math.Abs(value) < MinFlingPixelsPerSecond)
            return 0;
        return Math.Clamp(value, -MaxFlingPixelsPerSecond, MaxFlingPixelsPerSecond);
    }
}