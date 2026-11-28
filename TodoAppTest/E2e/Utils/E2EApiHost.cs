using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Headless;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using TodoApp;
using TodoApp.Infrastructure;
using TodoApp.Services;
using TodoAppApi;
using TodoAppTest.Integration.Infrastructure;

[assembly: AvaloniaTestApplication(typeof(TodoAppTest.E2e.Utils.AvalaniaInitializer))]

namespace TodoAppTest.E2e.Utils;

public static class E2EApiHost
{
    public static CustomWebApplicationFactory<Program> ApiFactory { get; private set; } = null!;
    public static IdentityService Identity { get; } = new();
    public static HttpMessageHandler ApiHandler { get; private set; } = null!;
    public static AppOptions Options { get; private set; } = null!;

    public static void Create()
    {
        var apiFactory = new CustomWebApplicationFactory<Program>();

        apiFactory.Services.GetRequiredService<TestAuthHandlerUserProvider>()
            .SetUser("admin", ["Admin"]);
        Identity.Set("e2e", "admin", "Admin");

        const string apiUrl = "http://localhost";
        ApiHandler = apiFactory.Server.CreateHandler();
        var options = new AppOptions { ApiUrl = apiUrl };
        ApiFactory = apiFactory;
        Options = options;
    }

    public static async ValueTask DisposeAsync() =>
        await ApiFactory.DisposeAsync();
}

public static class AvalaniaInitializer
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder
        .Configure(() => new App(
            E2EApiHost.Options,
            new ClassicDesktopStyleApplicationLifetime(),
            E2EApiHost.Identity,
            E2EApiHost.ApiHandler))
        .WithInterFont()
        .LogToTrace()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = true });
}