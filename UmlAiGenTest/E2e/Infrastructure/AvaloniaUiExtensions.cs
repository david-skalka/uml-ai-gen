using System.Collections;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using UmlAiGen;

namespace UmlAiGenTest.E2e.Infrastructure;

internal static class AvaloniaUiExtensions
{
    public static void MouseClick(this Control control)
    {
        if (!control.IsVisible || !control.IsEnabled)
            throw new InvalidOperationException($"{control.GetType().Name} is not clickable.");

        var topLevel = TopLevel.GetTopLevel(control)
                       ?? throw new InvalidOperationException($"{control.GetType().Name} has no TopLevel.");

        var localCenter = new Point(control.Bounds.Width / 2, control.Bounds.Height / 2);
        var point = control.TranslatePoint(localCenter, topLevel)
                    ?? throw new InvalidOperationException($"Cannot map {control.GetType().Name} to window.");

        topLevel.MouseMove(point);
        topLevel.MouseDown(point, MouseButton.Left);
        topLevel.MouseUp(point, MouseButton.Left);
    }

    public static void TypeText(this TextBox textBox, string text)
    {
        var topLevel = TopLevel.GetTopLevel(textBox)
                       ?? throw new InvalidOperationException("TextBox has no TopLevel.");

        textBox.Focus();
        textBox.Text = "";
        topLevel.KeyTextInput(text);
    }

    public static T FindComponent<T>(this Visual root, Func<T, bool>? predicate = null)
        where T : Visual =>
        FindDescendant(root, predicate)
        ?? throw new InvalidOperationException($"{typeof(T).Name} not found.");

    public static Task<T> WaitForComponentAsync<T>(
        Func<T, bool>? predicate = null,
        int timeoutMs = 10000)
        where T : Visual =>
        WaitForAsync(() => FindDescendant(ResolveRoot(), predicate), timeoutMs);

    public static IReadOnlyList<T> BoundItems<T>(this Visual root, string boundMember)
    {
        foreach (var visual in SelfAndDescendants(root))
        {
            if (visual is not AvaloniaObject target)
                continue;

            var property = ItemsSourceProperty(target.GetType());
            if (property is null || !target.IsBoundTo(property, boundMember))
                continue;

            return (target.GetValue(property) as IEnumerable ?? Array.Empty<object>()).OfType<T>().ToList();
        }

        throw new InvalidOperationException($"No ItemsSource bound to '{boundMember}'.");
    }

    private static AvaloniaProperty? ItemsSourceProperty(Type type)
    {
        var field = type.GetField(
            "ItemsSourceProperty",
            BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
        return field?.GetValue(null) as AvaloniaProperty;
    }

    private static IEnumerable<Visual> SelfAndDescendants(Visual root) =>
        new[] { root }.Concat(root.GetVisualDescendants());

    private static T? FindDescendant<T>(Visual root, Func<T, bool>? predicate)
        where T : Visual
    {
        foreach (var visual in root.GetVisualDescendants().OfType<T>())
            if (predicate is null || predicate(visual))
                return visual;

        return null;
    }

    private static Visual ResolveRoot()
    {
        if (Application.Current is App { Shell: { } shell })
            return TopLevel.GetTopLevel(shell) ?? shell;

        throw new InvalidOperationException("No visual root for WaitForComponentAsync.");
    }

    private static async Task<T> WaitForAsync<T>(Func<T?> find, int timeoutMs)
        where T : class
    {
        var start = Environment.TickCount64;
        while (true)
        {
            var hit = find();
            if (hit is not null)
                return hit;

            if (Environment.TickCount64 - start > timeoutMs)
                throw new TimeoutException($"Timed out waiting for {typeof(T).Name}.");

            await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
            await Task.Delay(50);
        }
    }
}
