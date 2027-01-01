using System.Collections;
using System.Linq.Expressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using static UmlAiGen.Sdk.Extensions.ObservableExtensions;

namespace UmlAiGen.Sdk.Automation;

public sealed class ComponentAutomation<TPage, TVm>(
    TPage control,
    AutomationLoggerProvider loggerProvider)
    where TPage : Control
    where TVm : class
{
    public TVm Vm => (TVm)control.DataContext!;

    public async Task WaitForCommand(
        Expression<Func<TVm, object>> command,
        int timeoutMs = 2000)
    {
        var key = $"{typeof(TVm).Name}.{((MemberExpression)command.Body).Member.Name}";
        await WaitUntilAsync(
            _ => Task.FromResult(loggerProvider.Messages.Any(m =>
                m.Contains("[COMMAND EXIT]", StringComparison.Ordinal)
                && m.Contains(key, StringComparison.Ordinal))),
            timeoutMs,
            msg: $"Timed out waiting for [COMMAND EXIT] {key}.");
    }

    public Task Click(ISelector selector)
    {
        var target = selector.Find(control);
        if (!target.IsVisible || !target.IsEnabled)
            throw new InvalidOperationException($"{target.GetType().Name} is not clickable.");

        var topLevel = TopLevel.GetTopLevel(target)
                       ?? throw new InvalidOperationException($"{target.GetType().Name} has no TopLevel.");

        var localCenter = new Point(target.Bounds.Width / 2, target.Bounds.Height / 2);
        var point = target.TranslatePoint(localCenter, topLevel)
                    ?? throw new InvalidOperationException($"Cannot map {target.GetType().Name} to window.");

        topLevel.MouseMove(point);
        topLevel.MouseDown(point, MouseButton.Left);
        topLevel.MouseUp(point, MouseButton.Left);
        return Task.CompletedTask;
    }

    public Task Fill(ISelector selector, string text)
    {
        var textBox = (TextBox)selector.Find(control);
        var topLevel = TopLevel.GetTopLevel(textBox)
                       ?? throw new InvalidOperationException("TextBox has no TopLevel.");

        textBox.Focus();
        textBox.Text = "";
        topLevel.KeyTextInput(text);
        return Task.CompletedTask;
    }

    public Task Select(ISelector selector, object? value)
    {
        ((ComboBox)selector.Find(control)).SelectedItem = value;
        return Task.CompletedTask;
    }

    public Task SelectRow<TItem>(ISelector selector, Func<TItem, bool> match)
    {
        var grid = (DataGrid)selector.Find(control);
        grid.SelectedItem = ItemsSync<TItem>(selector).Single(match);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<TItem>> Items<TItem>(ISelector selector) =>
        Task.FromResult(ItemsSync<TItem>(selector));

    public async Task UseDialog<TDialog, TDialogVm>(Func<ComponentAutomation<TDialog, TDialogVm>, Task> body)
        where TDialog : Control
        where TDialogVm : class
    {
        var topLevel = TopLevel.GetTopLevel(control)
                       ?? throw new InvalidOperationException($"{control.GetType().Name} has no TopLevel.");
        await WaitUntilAsync(
            async _ => await Dispatcher.UIThread.InvokeAsync(() => topLevel.GetVisualDescendants().OfType<TDialog>().Any()),
            2000,
            msg: $"Timed out waiting for {typeof(TDialog).Name}.");
        var dialog = topLevel.GetVisualDescendants().OfType<TDialog>().Single();
        await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Loaded);
        await body(new ComponentAutomation<TDialog, TDialogVm>(dialog, loggerProvider));
    }

    private IReadOnlyList<TItem> ItemsSync<TItem>(ISelector selector) =>
        selector.Find(control).GetValue(selector.Property) switch
        {
            IEnumerable source => [.. source.OfType<TItem>()],
            _ => []
        };
}
