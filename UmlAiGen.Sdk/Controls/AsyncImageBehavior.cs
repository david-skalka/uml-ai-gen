using System.Reactive;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using UmlAiGen.Sdk.Infrastructure;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace UmlAiGen.Sdk.Controls;

public static class AsyncImageBehavior
{
    private const int DefaultIdleMilliseconds = 120;
    private const int DefaultDecodeWidth = 192;

    public static ILogger Logger { get; set; } = NullLogger.Instance;

    public static readonly AttachedProperty<string> UrlProperty =
        AvaloniaProperty.RegisterAttached<Image, string>("Url", typeof(AsyncImageBehavior), "");

    private static readonly AttachedProperty<int> IdleMillisecondsProperty =
        AvaloniaProperty.RegisterAttached<Image, int>("IdleMilliseconds", typeof(AsyncImageBehavior),
            DefaultIdleMilliseconds);

    public static readonly AttachedProperty<int> DecodeWidthProperty =
        AvaloniaProperty.RegisterAttached<Image, int>("DecodeWidth", typeof(AsyncImageBehavior),
            DefaultDecodeWidth);

    public static readonly AttachedProperty<Func<string, CancellationToken, Task<byte[]>>?> FetchProperty =
        AvaloniaProperty.RegisterAttached<Image, Func<string, CancellationToken, Task<byte[]>>?>(
            "Fetch", typeof(AsyncImageBehavior));

    private static readonly ConditionalWeakTable<Image, Host> Hosts = new();

    static AsyncImageBehavior()
    {
        UrlProperty.Changed.AddClassHandler<Image>(OnChanged);
        IdleMillisecondsProperty.Changed.AddClassHandler<Image>(OnChanged);
        DecodeWidthProperty.Changed.AddClassHandler<Image>(OnChanged);
        FetchProperty.Changed.AddClassHandler<Image>(OnChanged);
    }

    public static string GetUrl(Image image) => image.GetValue(UrlProperty);
    public static void SetUrl(Image image, string value) => image.SetValue(UrlProperty, value);

    private static int GetIdleMilliseconds(Image image) => image.GetValue(IdleMillisecondsProperty);

    public static int GetDecodeWidth(Image image) => image.GetValue(DecodeWidthProperty);
    public static void SetDecodeWidth(Image image, int value) => image.SetValue(DecodeWidthProperty, value);

    public static Func<string, CancellationToken, Task<byte[]>>? GetFetch(Image image) =>
        image.GetValue(FetchProperty);

    public static void SetFetch(Image image, Func<string, CancellationToken, Task<byte[]>>? value) =>
        image.SetValue(FetchProperty, value);

    private static void OnChanged(Image image, AvaloniaPropertyChangedEventArgs _) =>
        Hosts.GetValue(image, static img => new Host(img)).OnBindingsChanged();

    private sealed class Host : IDisposable
    {
        private readonly Image _image;
        private readonly IdleDetector _idle;
        private readonly Subject<Unit> _bindings = new();
        private readonly IDisposable _subscription;
        private Point _lastPoint;
        private Bitmap? _bitmap;

        public Host(Image image)
        {
            _image = image;
            _idle = new IdleDetector(IsStationary, () => GetIdleMilliseconds(_image), 50);

            _subscription = _bindings
                .Select(_ =>
                    _idle.Idle
                        .Select(_ => Load())
                        .Switch())
                .Switch()
                .ObserveOn(AvaloniaScheduler.Instance)
                .Subscribe(Apply);
        }

        public void OnBindingsChanged()
        {
            _bitmap?.Dispose();
            _image.Source = _bitmap = null;
            TrySamplePoint(out _lastPoint);
            _bindings.OnNext(Unit.Default);
            _idle.Reset();
        }

        public void Dispose()
        {
            _subscription.Dispose();
            _idle.Dispose();
            _bindings.Dispose();
            _bitmap?.Dispose();
            _bitmap = null;
        }

        private IObservable<Bitmap> Load()
        {
            var fetch = GetFetch(_image);
            var url = GetUrl(_image);
            if (fetch is null || string.IsNullOrEmpty(url))
                return Observable.Empty<Bitmap>();

            return Observable.FromAsync(ct => FetchBitmapAsync(fetch, url, ct))
                .Catch<Bitmap, Exception>(ex =>
                {
                    switch (ex)
                    {
                        case OperationCanceledException:
                            return Observable.Empty<Bitmap>();
                        case HttpRequestException http:
                            Logger.LogWarning(http, "Image fetch failed {StatusCode} {Url}",
                                http.StatusCode, url);
                            return Observable.Empty<Bitmap>();
                        default:
                            Logger.LogError(ex, "Image load failed {Url}", url);
                            return Observable.Empty<Bitmap>();
                    }
                });
        }

        private async Task<Bitmap> FetchBitmapAsync(
            Func<string, CancellationToken, Task<byte[]>> fetch,
            string url,
            CancellationToken ct)
        {
            var bytes = await fetch(url, ct).ConfigureAwait(true);
            ct.ThrowIfCancellationRequested();

            await using var stream = new MemoryStream(bytes);
            return Bitmap.DecodeToWidth(stream, GetDecodeWidth(_image));
        }

        private void Apply(Bitmap bitmap)
        {
            _bitmap?.Dispose();
            _image.Source = _bitmap = bitmap;
        }

        private bool IsStationary()
        {
            if (!TrySamplePoint(out var point))
                return false;

            if (Math.Abs(point.Y - _lastPoint.Y) <= 0.5 && Math.Abs(point.X - _lastPoint.X) <= 0.5)
                return true;

            _lastPoint = point;
            return false;
        }

        private bool TrySamplePoint(out Point point)
        {
            point = default;
            var root = TopLevel.GetTopLevel(_image);
            var translated = root is null ? null : _image.TranslatePoint(new Point(0, 0), root);
            if (translated is null)
                return false;

            point = translated.Value;
            return true;
        }
    }

    private sealed class IdleDetector : IDisposable
    {
        private readonly Func<bool> _isIdle;
        private readonly Func<int> _idleMilliseconds;
        private readonly TimeSpan _tick;
        private readonly Subject<Unit> _reset = new();

        public IObservable<Unit> Idle { get; }

        public IdleDetector(Func<bool> isIdle, Func<int> idleMilliseconds, int tickMilliseconds)
        {
            _isIdle = isIdle;
            _idleMilliseconds = idleMilliseconds;
            _tick = TimeSpan.FromMilliseconds(Math.Max(1, tickMilliseconds));

            Idle = _reset
                .Select(_ => Observe())
                .Switch();
        }

        public void Reset() => _reset.OnNext(Unit.Default);

        public void Dispose() => _reset.Dispose();

        private IObservable<Unit> Observe()
        {
            var idle = TimeSpan.FromMilliseconds(Math.Max(0, _idleMilliseconds()));
            return Observable.Interval(_tick, AvaloniaScheduler.Instance)
                .Select(_ => _isIdle())
                .DistinctUntilChanged()
                .Where(isIdle => isIdle)
                .Select(_ => Observable.Timer(idle, AvaloniaScheduler.Instance))
                .Switch()
                .Take(1)
                .Select(_ => Unit.Default);
        }
    }
}
