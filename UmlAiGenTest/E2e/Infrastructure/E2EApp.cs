using DryIoc;
using Microsoft.Extensions.Logging;
using Refit;
using UmlAiGen;
using UmlAiGen.Infrastructure;
using UmlAiGen.Services;
using UmlAiGenApi;
using UmlAiGenTest.Integration.Infrastructure;

namespace UmlAiGenTest.E2e.Infrastructure;

// Created by Avalonia headless session via E2EAppBuilder.
// ReSharper disable once ClassNeverInstantiated.Global
public sealed class E2EApp() : App(new AppOptions { ApiUrl = "http://localhost" }, null)
{
    public static CustomWebApplicationFactory<Program>? ApiFactory { get; set; }

    public static void Reset() => ApiFactory = null;

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        base.RegisterTypes(containerRegistry);
        ConfigureTestContainer(containerRegistry.GetContainer(), ApiFactory!);
    }

    private static void ConfigureTestContainer(IContainer container, CustomWebApplicationFactory<Program> api)
    {
        var commandLog = new E2ECommandLog();
        ILoggerFactory loggerFactory = LoggerFactory.Create(b =>
        {
            b.AddProvider(commandLog);
            b.SetMinimumLevel(LogLevel.Information);
        });
        container.RegisterInstance(commandLog);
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

        var identity = new IdentityService();
        container.RegisterInstance(identity, IfAlreadyRegistered.Replace);

        ApiConfig.BaseAddress = api.Server.BaseAddress
                                ?? throw new InvalidOperationException("Test server has no BaseAddress.");
        var http = ApiConfig.CreateHttpClient(new BearerTokenHandler(identity)
        {
            InnerHandler = api.Server.CreateHandler()
        });
        container.RegisterInstance(http, IfAlreadyRegistered.Replace);

        var refit = RefitSettings.CamelCase().UseJsonContext(UmlAiGenJsonContext.Default);
        container.RegisterDelegate<IUmlAiGenApi>(
            _ => RestService.ForGenerated<IUmlAiGenApi>(http, refit),
            Reuse.Singleton,
            ifAlreadyRegistered: IfAlreadyRegistered.Replace);
    }
}
