using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using Ursa.Controls;

namespace TodoApp.Controls;

/// <summary>
///     Ionic-like dialog chrome: header / scrollable content / footer.
///     Also re-centers the Ursa <see cref="DialogControlBase" /> when the dialog size changes,
///     so hover/layout growth does not leave the overlay stuck off-center.
/// </summary>
[TemplatePart("PART_Root", typeof(Grid))]
public class DialogWrapper : ContentControl
{
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<DialogWrapper, string?>(nameof(Title));

    public static readonly StyledProperty<object?> FooterProperty =
        AvaloniaProperty.Register<DialogWrapper, object?>(nameof(Footer));

    public static readonly StyledProperty<bool> EnableContentScrollProperty =
        AvaloniaProperty.Register<DialogWrapper, bool>(nameof(EnableContentScroll), true);

    public static readonly StyledProperty<double> MaxHostWidthFractionProperty =
        AvaloniaProperty.Register<DialogWrapper, double>(nameof(MaxHostWidthFraction), 0.92);

    public static readonly StyledProperty<double> MaxHostHeightFractionProperty =
        AvaloniaProperty.Register<DialogWrapper, double>(nameof(MaxHostHeightFraction), 0.85);

    public static readonly StyledProperty<double> PreferredMaxWidthProperty =
        AvaloniaProperty.Register<DialogWrapper, double>(nameof(PreferredMaxWidth), 560);

    private DialogControlBase? _dialog;
    private OverlayDialogHost? _host;

    private Size _lastDialogSize;
    private bool _repositioning;

    static DialogWrapper()
    {
        AffectsMeasure<DialogWrapper>(TitleProperty, FooterProperty, EnableContentScrollProperty);
    }

    public DialogWrapper()
    {
        MinWidth = 280;
        AttachedToVisualTree += OnAttachedToVisualTree;
        DetachedFromVisualTree += OnDetachedFromVisualTree;
    }

    /// <summary>String title rendered by the control theme (H5). No custom header chrome.</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    public bool EnableContentScroll
    {
        get => GetValue(EnableContentScrollProperty);
        set => SetValue(EnableContentScrollProperty, value);
    }

    public double MaxHostWidthFraction
    {
        get => GetValue(MaxHostWidthFractionProperty);
        set => SetValue(MaxHostWidthFractionProperty, value);
    }

    public double MaxHostHeightFraction
    {
        get => GetValue(MaxHostHeightFractionProperty);
        set => SetValue(MaxHostHeightFractionProperty, value);
    }

    public double PreferredMaxWidth
    {
        get => GetValue(PreferredMaxWidthProperty);
        set => SetValue(PreferredMaxWidthProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        ApplyHostConstraints();
        TryHookRecenter();
    }

    private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        ApplyHostConstraints();
        TryHookRecenter();
        if (TopLevel.GetTopLevel(this) is { } topLevel)
            topLevel.PropertyChanged += OnTopLevelPropertyChanged;
    }

    private void OnDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is { } topLevel)
            topLevel.PropertyChanged -= OnTopLevelPropertyChanged;
        UnhookRecenter();
    }

    private void OnTopLevelPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TopLevel.ClientSizeProperty)
        {
            ApplyHostConstraints();
            Recenter();
        }
    }

    private void ApplyHostConstraints()
    {
        var host = this.FindAncestorOfType<OverlayDialogHost>();
        Size size;
        if (host is { Bounds.Width: > 0, Bounds.Height: > 0 })
            size = host.Bounds.Size;
        else if (TopLevel.GetTopLevel(this) is { ClientSize: var client } &&
                 client.Width > 0 && client.Height > 0)
            size = client;
        else
            return;

        MaxWidth = Math.Min(PreferredMaxWidth, size.Width * MaxHostWidthFraction);
        MaxHeight = size.Height * MaxHostHeightFraction;
    }

    private void TryHookRecenter()
    {
        UnhookRecenter();
        _dialog = this.FindAncestorOfType<DialogControlBase>();
        _host = this.FindAncestorOfType<OverlayDialogHost>();
        if (_dialog is null || _host is null)
            return;

        _dialog.LayoutUpdated += OnDialogLayoutUpdated;
        Recenter();
    }

    private void UnhookRecenter()
    {
        if (_dialog is not null)
            _dialog.LayoutUpdated -= OnDialogLayoutUpdated;
        _dialog = null;
        _host = null;
        _lastDialogSize = default;
    }

    private void OnDialogLayoutUpdated(object? sender, EventArgs e)
    {
        Recenter();
    }

    private void Recenter()
    {
        if (_repositioning || _dialog is null || _host is null)
            return;

        var size = _dialog.Bounds.Size;
        if (size.Width <= 0 || size.Height <= 0)
            return;

        if (AlmostEqual(size, _lastDialogSize))
            return;

        var hostBounds = _host.Bounds;
        var pad = _host.SafePadding;
        var availW = hostBounds.Width - pad.Left - pad.Right;
        var availH = hostBounds.Height - pad.Top - pad.Bottom;
        if (availW <= 0 || availH <= 0)
            return;

        var left = pad.Left + Math.Max(0, (availW - size.Width) / 2);
        var top = pad.Top + Math.Max(0, (availH - size.Height) / 2);

        _repositioning = true;
        try
        {
            Canvas.SetLeft(_dialog, left);
            Canvas.SetTop(_dialog, top);
            _lastDialogSize = size;
        }
        finally
        {
            _repositioning = false;
        }
    }

    private static bool AlmostEqual(Size a, Size b)
    {
        return Math.Abs(a.Width - b.Width) < 0.5 && Math.Abs(a.Height - b.Height) < 0.5;
    }
}
