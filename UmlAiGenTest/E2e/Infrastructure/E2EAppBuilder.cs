using Avalonia;
using Avalonia.Headless;

[assembly: AvaloniaTestApplication(typeof(UmlAiGenTest.E2e.Infrastructure.E2EAppBuilder))]

namespace UmlAiGenTest.E2e.Infrastructure;

public static class E2EAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<E2EApp>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}
