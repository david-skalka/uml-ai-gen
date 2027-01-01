using Avalonia.Headless.NUnit;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Sdk.Extensions;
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
        await _e.Page.Fill(x => x.LoginName, "admin");
        await _e.Page.Fill(x => x.Password, "admin");
        await _e.ClearCommandLog();
        await _e.Page.ClickCommand(x => x.LoginCommand);
        await _e.Page.WaitForCommand(x => x.LoginCommand);
    }

}
