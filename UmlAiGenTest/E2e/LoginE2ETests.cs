using Avalonia.Controls;
using Avalonia.Headless.NUnit;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.ViewModels.Login;
using UmlAiGen.Views.Login;
using UmlAiGenTest.E2e.Infrastructure;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class LoginE2ETests
{

    private ApplicationAutomation _e = null!;
    private ComponentAutomation<LoginPageView, LoginPageViewModel> _page = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        var session = await PageTestHarness.OpenAsync<LoginPageView, LoginPageViewModel>(_ => Task.CompletedTask);
        _e = session.Application;
        _page = session.Page;
    }

    [TearDown]
    public void TearDown()
    {
        PageTestHarness.TeardownMocks();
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

}
