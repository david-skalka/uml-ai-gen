using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace UmlAiGen.Controls;

/// <summary>
///     Dialog chrome: header / scrollable content / footer.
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

    private static readonly StyledProperty<double> MaxHostWidthFractionProperty =
        AvaloniaProperty.Register<DialogWrapper, double>(nameof(MaxHostWidthFraction), 0.92);

    private static readonly StyledProperty<double> MaxHostHeightFractionProperty =
        AvaloniaProperty.Register<DialogWrapper, double>(nameof(MaxHostHeightFraction), 0.85);

    public static readonly StyledProperty<double> PreferredMaxWidthProperty =
        AvaloniaProperty.Register<DialogWrapper, double>(nameof(PreferredMaxWidth), 560);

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
    }

    private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        ApplyHostConstraints();
        if (TopLevel.GetTopLevel(this) is { } topLevel)
            topLevel.PropertyChanged += OnTopLevelPropertyChanged;
    }

    private void OnDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is { } topLevel)
            topLevel.PropertyChanged -= OnTopLevelPropertyChanged;
    }

    private void OnTopLevelPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TopLevel.ClientSizeProperty)
            ApplyHostConstraints();
    }

    private void ApplyHostConstraints()
    {
        Size size;
        if (TopLevel.GetTopLevel(this) is { ClientSize: { Width: > 0, Height: > 0 } client })
            size = client;
        else
            return;

        MaxWidth = Math.Min(PreferredMaxWidth, size.Width * MaxHostWidthFraction);
        MaxHeight = size.Height * MaxHostHeightFraction;
    }
}
