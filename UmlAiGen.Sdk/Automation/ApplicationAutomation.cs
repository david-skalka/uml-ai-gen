using System.Linq.Expressions;
using Avalonia.Controls;
using static UmlAiGen.Sdk.Extensions.ObservableExtensions;

namespace UmlAiGen.Sdk.Automation;

[System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "ParameterOnlyUsedForPreconditionCheck.Local")]
public sealed class ApplicationAutomation<TPage, TVm>(
    AutomationLoggerProvider loggerProvider,
    ComponentAutomation<TPage, TVm> page)
    where TPage : Control
    where TVm : class
{
    public ComponentAutomation<TPage, TVm> Page { get; } = page;

    public Task ClearCommandLog()
    {
        while (loggerProvider.Messages.TryDequeue(out _))
        {
        }

        return Task.CompletedTask;
    }

    public async Task WaitForCommand(
        Expression<Func<TVm, object>> command,
        int timeoutMs = 10000)
    {
        var key = $"{typeof(TVm).Name}.{((MemberExpression)command.Body).Member.Name}";
        await WaitUntilAsync(
            _ => Task.FromResult(loggerProvider.Messages.Any(m =>
                m.Contains("[COMMAND EXIT]", StringComparison.Ordinal)
                && m.Contains(key, StringComparison.Ordinal))),
            TimeSpan.FromMilliseconds(50),
            TimeSpan.FromMilliseconds(timeoutMs),
            () => new TimeoutException($"Timed out waiting for [COMMAND EXIT] {key}."));
    }
}
