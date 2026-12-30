using System.Collections;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using UmlAiGen.Sdk.Input.GestureRecognizers;

namespace UmlAiGen.Sdk.Controls;

public sealed class PooledItemsPresenter : Canvas
{
    private const double PointerWheelLineHeight = 50;
    private const double OffsetEpsilon = 0.01;

    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<PooledItemsPresenter, IEnumerable?>(nameof(ItemsSource));

    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<PooledItemsPresenter, IDataTemplate?>(nameof(ItemTemplate));

    public static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<PooledItemsPresenter, double>(nameof(ItemHeight), 136);

    private readonly List<ContentControl> _sequences = [];
    private readonly BrowserScrollGestureRecognizer _scrollRecognizer = new()
    {
        CanVerticallyScroll = true,
        IsScrollInertiaEnabled = true,
        ScrollStartDistance = 5
    };

    private double _baseTransition;
    private double _offset;
    private int _position = int.MinValue;
    private double _symbolHeight;

    public PooledItemsPresenter()
    {
        ClipToBounds = true;
        Focusable = true;
        Background = Brushes.Transparent;
        GestureRecognizers.Add(_scrollRecognizer);
        AddHandler(ScrollGestureEvent, OnScrollGesture);
        SizeChanged += OnSizeChanged;
    }

    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public double ItemHeight
    {
        get => GetValue(ItemHeightProperty);
        set => SetValue(ItemHeightProperty, value);
    }

    private void Stop()
    {
        _offset = 0;
        _baseTransition = 0;
        _position = int.MinValue;
        Children.Clear();
        _sequences.Clear();
    }

    private void Start()
    {
        _offset = 0;
        _baseTransition = 0;
        _position = int.MinValue;
        _symbolHeight = ItemHeight;
        InitSequences();
        Update();
    }

    private void OnSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        var o = _offset;
        Stop();
        GestureRecognizers.Remove(_scrollRecognizer);
        if (ItemsSource is not IList { Count: > 0 } items)
            return;

        Start();
        if (items.Count * ItemHeight > Bounds.Height)
            GestureRecognizers.Add(_scrollRecognizer);
        _offset = Math.Clamp(o, 0, MaxOffset());
        Update();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != ItemsSourceProperty)
            return;

        Stop();
        GestureRecognizers.Remove(_scrollRecognizer);
        if (ItemsSource is not IList { Count: > 0 } items)
            return;

        Start();
        if (items.Count * ItemHeight > Bounds.Height)
            GestureRecognizers.Add(_scrollRecognizer);
    }

    private double MaxOffset()
    {
        var items = (IList)ItemsSource!;
        return Math.Max(0, items.Count * ItemHeight - Bounds.Height);
    }

    private void OnScrollGesture(object? sender, ScrollGestureEventArgs e)
    {
        var maxOffset = MaxOffset();
        var proposed = _offset + e.Delta.Y;
        var next = Math.Clamp(proposed, 0, maxOffset);
        if (Math.Abs(next - proposed) > OffsetEpsilon)
            e.ShouldEndScrollGesture = true;
        _offset = next;
        Update();
        e.Handled = true;
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        if (ItemsSource is not IList items || items.Count == 0)
        {
            base.OnPointerWheelChanged(e);
            return;
        }

        var maxOffset = MaxOffset();
        if (maxOffset <= 0)
        {
            base.OnPointerWheelChanged(e);
            return;
        }

        var y = Math.Clamp(_offset - e.Delta.Y * PointerWheelLineHeight, 0, maxOffset);
        var offsetChanged = Math.Abs(y - _offset) > OffsetEpsilon;
        _offset = y;
        if (offsetChanged)
            Update();

        e.Handled = offsetChanged;
    }

    private void InitSequences()
    {
        Children.Clear();
        _sequences.Clear();

        var w = Bounds.Width;
        var visible = Math.Min(8, Math.Max(1, (int)Math.Ceiling(Bounds.Height / _symbolHeight)));
        var template = ItemTemplate;

        for (var i = -1; i < visible + 1; i++)
        {
            var card = new ContentControl
            {
                Width = w,
                Height = _symbolHeight,
                ContentTemplate = template,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch
            };
            SetLeft(card, 0);
            SetTop(card, _symbolHeight * i + _baseTransition);
            Children.Add(card);
            _sequences.Add(card);
        }
    }

    private void Update()
    {
        if (_sequences.Count == 0)
            return;

        var items = (IList)ItemsSource!;
        var n = items.Count;
        var target = (int)Math.Floor(_offset / _symbolHeight);
        _baseTransition = -(_offset - target * _symbolHeight);

        if (_position == int.MinValue || Math.Abs(target - _position) >= _sequences.Count)
        {
            _position = target;
            for (var i = 0; i < _sequences.Count; i++)
                ApplyItem(_sequences[i], _position + i - 1, items, n);
        }

        while (target > _position)
        {
            _position++;

            var card = _sequences[0];
            _sequences.RemoveAt(0);
            ApplyItem(card, _position + _sequences.Count - 1, items, n);
            _sequences.Add(card);
        }

        while (target < _position)
        {
            _position--;

            var card = _sequences[^1];
            _sequences.RemoveAt(_sequences.Count - 1);
            ApplyItem(card, _position - 1, items, n);
            _sequences.Insert(0, card);
        }

        for (var i = 0; i < _sequences.Count; i++)
            SetTop(_sequences[i], _symbolHeight * (i - 1) + _baseTransition);
    }

    private static void ApplyItem(ContentControl card, int index, IList items, int n)
    {
        card.IsVisible = index >= 0 && index < n;
        if (card.IsVisible)
            card.Content = items[index];
    }
}
