using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using static UmlAiGen.Sdk.Extensions.ObservableExtensions;

namespace UmlAiGen.Sdk.Automation.Server;

public sealed class AutomationWebServer : IAsyncDisposable
{
    private readonly Dictionary<string, object> _active = new();
    private readonly AutomationLoggerProvider _loggerProvider;
    private readonly string _regionName;
    private readonly IReadOnlyList<AutomationInfo> _automationInfos;
    private readonly WebApplication _webApp;

    public AutomationWebServer(
        AutomationLoggerProvider loggerProvider,
        string regionName,
        IReadOnlyList<Type> automationTypes,
        string url)
    {
        _loggerProvider = loggerProvider;
        _regionName = regionName;
        _automationInfos = [.. automationTypes.Select(AutomationDiscovery.Get)];
        _webApp = Build(url);
    }

    public Task StartAsync() => _webApp.StartAsync();

    public Task StopAsync() => _webApp.StopAsync();

    public ValueTask DisposeAsync() => _webApp.DisposeAsync();

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "InvokeAsExtensionMember")]
    private WebApplication Build(string url)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseUrls(url);
        var web = builder.Build();

        web.UseExceptionHandler(errorApp => errorApp.Run(async context =>
        {
            var error = context.Features.Get<IExceptionHandlerFeature>()!.Error;
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync(error.ToString());
        }));

        web.MapGet("/discover", () => _automationInfos);

        web.MapPost("/navigate", async (string view) =>
        {
            var info = _automationInfos.Single(i => i.View == view);
            await Dispatcher.UIThread.InvokeAsync(() =>
                ContainerLocator.Current.Resolve<IRegionManager>().RequestNavigate(_regionName, info.View));
            await FindViewControlAsync(info.ViewType);
            return Results.NoContent();
        });

        web.MapPost("/activate", async (string name) =>
        {
            var info = _automationInfos.Single(i => i.Name == name);
            var control = await FindViewControlAsync(info.ViewType);

            var pageType = typeof(ComponentAutomation<,>).MakeGenericType(info.ViewType, info.ViewModelType);
            var page = Activator.CreateInstance(
                pageType,
                control,
                _loggerProvider,
                new RealInstanceComponentAutomationDriver())!;
            _active[info.Name] = Activator.CreateInstance(info.AutomationType, page)!;
            return Results.NoContent();
        });

        web.MapPost("/invoke", async (string name, string method, HttpRequest request) =>
        {
            var args = await request.ReadFromJsonAsync<JsonElement>();
            _loggerProvider.Clear();
            var automation = _active[name];

            var methodInfo = _automationInfos
                .Single(i => i.Name == name)
                .Methods
                .Single(m => m.Name == method)
                .Method;
            var parameters = methodInfo.GetParameters()
                .Select(p => JsonSerializer.Deserialize(
                    args.GetProperty(p.Name!), p.ParameterType)!)
                .ToArray();

            var result = await Dispatcher.UIThread.InvokeAsync<Task>(() =>
                (Task)methodInfo.Invoke(automation, parameters)!);
            await result;

            return methodInfo.ReturnType.IsGenericType
                ? Results.Ok(methodInfo.ReturnType.GetProperty("Result")!.GetValue(result))
                : Results.NoContent();
        });

        return web;
    }

    private static async Task<Control> FindViewControlAsync(Type viewType)
    {
        if (Application.Current!.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime lifetime)
            throw new InvalidOperationException("Classic desktop application lifetime is required.");
        var root = lifetime.MainWindow!;
        await WaitUntilAsync(
            async _ => await Dispatcher.UIThread.InvokeAsync(() =>
                root.GetVisualDescendants().Any(viewType.IsInstanceOfType)),
            10000,
            msg: $"Timed out waiting for {viewType.Name}.");
        await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Loaded);
        return await Dispatcher.UIThread.InvokeAsync(() =>
            root.GetVisualDescendants().OfType<Control>().Single(viewType.IsInstanceOfType));
    }

}
