using Avalonia;
using Avalonia.Headless;

namespace TodoAppTest.E2e.Infrastructure;

public static class E2EAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<E2EApp>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}
