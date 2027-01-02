using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Microsoft.Extensions.DependencyInjection;
using UmlAiGen;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Sdk.Test.Automation;
using UmlAiGen.Services;
using UmlAiGenApi;
using UmlAiGenTest.Integration.Infrastructure;
using UmlAiGenTest.Integration.Seeders;
using static UmlAiGen.Sdk.Extensions.ObservableExtensions;

namespace UmlAiGenTest.E2e.Infrastructure;

public static class PageTestHarness
{
    public static async Task<ComponentAutomation<TView, TVm>> OpenAsync<TView, TVm>(
        Func<ComponentAutomation<TView, TVm>, Task> waitForReady)
        where TView : Control
        where TVm : class
    {
        var app = (E2EApp)Application.Current!;
        var identity = app.Container.Resolve<IdentityService>();
        var loggerProvider = app.Container.Resolve<AutomationLoggerProvider>();
        loggerProvider.Clear();

        identity.Clear();
        if (TestContext.CurrentContext.Test.Properties.Get("MockAppUser") is string appUser)
        {
            var parts = appUser.Split(';');
            identity.Set("e2e-token", parts[0], parts[1]);
        }

        app.Container.Resolve<IRegionManager>()
            .RequestNavigate(RegionNames.ContentRegion, typeof(TView).Name);
        var root = app.Root;
        await WaitUntilAsync(
            async _ => await Dispatcher.UIThread.InvokeAsync(() => root.GetVisualDescendants().OfType<TView>().Any()),
            TimeSpan.FromMilliseconds(50),
            TimeSpan.FromSeconds(10),
            () => new TimeoutException($"Timed out waiting for {typeof(TView).Name}."));
        var control = root.GetVisualDescendants().OfType<TView>().Single();
        await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Loaded);
        var page = new ComponentAutomation<TView, TVm>(control, loggerProvider, new NativeComponentAutomationDriver());
        await waitForReady(page);
        return page;
    }

    public static void TeardownMocks()
    {
        E2ESetUpFixture.ApiFactory.Services.GetRequiredService<TestAuthHandlerUserProvider>().SetUser("", []);

        if (TestContext.CurrentContext.Test.Properties.Get("Seeder") is not string seeder)
            return;

        var seederInstance = (ISeeder)Activator.CreateInstance(Type.GetType(seeder)!)!;
        seederInstance.Clear(
            E2ESetUpFixture.ApiFactory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }

    public static void SetupMocks()
    {
        if (TestContext.CurrentContext.Test.Properties.Get("Seeder") is string seeder)
        {
            var seederInstance = (ISeeder)Activator.CreateInstance(Type.GetType(seeder)!)!;
            var db = E2ESetUpFixture.ApiFactory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>();
            seederInstance.Clear(db);
            seederInstance.Seed(db);
        }

        if (TestContext.CurrentContext.Test.Properties.Get("MockApiUser") is not string userInfo)
            return;

        var parts = userInfo.Split(';');
        E2ESetUpFixture.ApiFactory.Services.GetRequiredService<TestAuthHandlerUserProvider>()
            .SetUser(parts[0], parts[1].Split(','));
    }

}
