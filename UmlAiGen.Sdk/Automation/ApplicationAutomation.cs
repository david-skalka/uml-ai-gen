using Avalonia.Controls;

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
}
