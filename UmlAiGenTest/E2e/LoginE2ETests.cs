using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.NUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Microsoft.Extensions.DependencyInjection;
using UmlAiGen;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Services;
using UmlAiGen.ViewModels.Login;
using UmlAiGen.Views.Login;
using UmlAiGenApi;
using UmlAiGenTest.E2e.Infrastructure;
using static UmlAiGen.Sdk.Extensions.ObservableExtensions;
using UmlAiGenTest.Integration.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class LoginE2ETests
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1859:Use concrete types when possible for improved performance")]
    private ApplicationAutomation _e = null!;
    private ComponentAutomation<LoginPageView, LoginPageViewModel> _page = null!;

    [SetUp]
    public async Task SetUp()
    {
        MockSetup();
        var app = (E2EApp)Application.Current!;
        _e = new ApplicationAutomation(app.Container.Resolve<AutomationLoggerProvider>());
        OpenShell(app);
        app.Container.Resolve<IdentityService>().Clear();
        app.Container.Resolve<IRegionManager>()
            .RequestNavigate(RegionNames.ContentRegion, nameof(LoginPageView));
        var root = app.Root;
        await WaitUntilAsync(
            async _ => await Dispatcher.UIThread.InvokeAsync(() => root.GetVisualDescendants().OfType<LoginPageView>().Any()),
            TimeSpan.FromMilliseconds(50),
            TimeSpan.FromSeconds(10),
            () => new TimeoutException("Timed out waiting for LoginPageView."));
        var control = root.GetVisualDescendants().OfType<LoginPageView>().Single();
        await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Loaded);
        _page = new ComponentAutomation<LoginPageView, LoginPageViewModel>(control);
    }

    [TearDown]
    public void TearDown()
    {
        MockTeardown();
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    public async Task Login_navigates_home()
    {
        await _page.Fill(new BindingPathSelector<LoginPageViewModel>(TextBox.TextProperty, vm => vm.LoginName), "admin");
        await _page.Fill(new BindingPathSelector<LoginPageViewModel>(TextBox.TextProperty, vm => vm.Password), "admin");
        await _e.ClearCommandLog();
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.LoginCommand)));
        await _e.WaitForCommand<LoginPageViewModel>(x => x.LoginCommand);
    }

    private static void MockSetup()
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

    private static void MockTeardown()
    {
        E2ESetUpFixture.ApiFactory.Services.GetRequiredService<TestAuthHandlerUserProvider>().SetUser("", []);

        if (TestContext.CurrentContext.Test.Properties.Get("Seeder") is not string seeder)
            return;

        var seederInstance = (ISeeder)Activator.CreateInstance(Type.GetType(seeder)!)!;
        seederInstance.Clear(
            E2ESetUpFixture.ApiFactory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }

    private static void OpenShell(E2EApp app)
    {
        if (app.Shell is Window shellWindow)
        {
            shellWindow.Width = 1024;
            shellWindow.Height = 768;
            if (!shellWindow.IsVisible)
                shellWindow.Show();
        }
        else
        {
            new Window { Width = 1024, Height = 768, Content = app.Shell }.Show();
        }
    }

}
