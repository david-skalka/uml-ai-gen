using Avalonia;
using Avalonia.Controls;
using DryIoc;
using Microsoft.Extensions.Logging;
using UmlAiGen;
using UmlAiGen.Infrastructure;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Services;

namespace UmlAiGenTest.E2e.Infrastructure;

// Created by Avalonia headless session via E2EAppBuilder.
// ReSharper disable once ClassNeverInstantiated.Global
public sealed class E2EApp() : App(E2ESetUpFixture.Client, new IdentityService(), null)
{
    public Visual Root => TopLevel.GetTopLevel(Shell!) ?? Shell!;

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        base.RegisterTypes(containerRegistry);
        ConfigureTestContainer(containerRegistry.GetContainer());
    }

    private static void ConfigureTestContainer(IContainer container)
    {
        var commandLog = new AutomationLoggerProvider();
        var loggerFactory = LoggerFactory.Create(b =>
        {
            b.AddProvider(commandLog);
            b.SetMinimumLevel(LogLevel.Information);
        });
        container.RegisterInstance(commandLog, IfAlreadyRegistered.Replace);
        container.RegisterInstance(loggerFactory, IfAlreadyRegistered.Replace);
        container.RegisterInstance(
            loggerFactory.CreateLogger<CommandFactory>(),
            IfAlreadyRegistered.Replace);
        container.RegisterDelegate(
            c => new CommandFactory(
                c.Resolve<ILogger<CommandFactory>>(),
                c.Resolve<ErrorHandlerService>(),
                c.Resolve<LoadingService>()),
            Reuse.Singleton,
            ifAlreadyRegistered: IfAlreadyRegistered.Replace);
    }
}
