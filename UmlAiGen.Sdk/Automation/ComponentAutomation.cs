using System.Collections;
using System.Linq.Expressions;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using static UmlAiGen.Sdk.Extensions.ObservableExtensions;

namespace UmlAiGen.Sdk.Automation;

public sealed class ComponentAutomation<TPage, TVm>(
    TPage control,
    AutomationLoggerProvider loggerProvider,
    IComponentAutomationDriver driver)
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

    public Task Click(ISelector selector) =>
        driver.Click(selector.Find(control));

    public Task Fill(ISelector selector, string text) =>
        driver.Fill((TextBox)selector.Find(control), text);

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
        await body(new ComponentAutomation<TDialog, TDialogVm>(dialog, loggerProvider, driver));
    }

    private IReadOnlyList<TItem> ItemsSync<TItem>(ISelector selector) =>
        selector.Find(control).GetValue(selector.Property) switch
        {
            IEnumerable source => [.. source.OfType<TItem>()],
            _ => []
        };
}
