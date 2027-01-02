using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace UmlAiGen.Sdk.Automation.Server;

public static class AutomationAppBuilderExtensions
{
    public static AppBuilder UseAutomation(this AppBuilder builder,
        IEnumerable<Type> automationTypes,
        string url) =>
        builder.AfterSetup(b =>
        {
            if (b.Instance!.ApplicationLifetime is not IControlledApplicationLifetime lifetime)
                return;
            AutomationWebServer? server = null;
            lifetime.Startup += async (_, _) =>
            {
                server = new AutomationWebServer(
                    ContainerLocator.Current.Resolve<AutomationLoggerProvider>(),
                    "ContentRegion",
                    [.. automationTypes],
                    url);
                await server.StartAsync();
            };
            lifetime.Exit += async (_, _) =>
            {
                if (server is not null)
                    await server.StopAsync();
            };
        });
}
