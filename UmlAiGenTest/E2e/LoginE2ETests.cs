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

    private ApplicationAutomation<LoginPageView, LoginPageViewModel> _e = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        _e = await PageTestHarness.OpenAsync<LoginPageView, LoginPageViewModel>(_ => Task.CompletedTask);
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
        await _e.Page.Fill(new BindingPathSelector<LoginPageViewModel>(TextBox.TextProperty, vm => vm.LoginName), "admin");
        await _e.Page.Fill(new BindingPathSelector<LoginPageViewModel>(TextBox.TextProperty, vm => vm.Password), "admin");
        await _e.ClearCommandLog();
        await _e.Page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _e.Page.Vm.LoginCommand)));
        await _e.WaitForCommand(x => x.LoginCommand);
    }

}
