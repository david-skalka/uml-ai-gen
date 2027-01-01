using Avalonia.Headless.NUnit;
using FluentAssertions;
using UmlAiGen.Automation;
using UmlAiGen.ViewModels.Login;
using UmlAiGen.Views.Login;
using UmlAiGenTest.E2e.Infrastructure;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class LoginE2ETests
{

    private LoginComponentAutomation _e = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        _e = new LoginComponentAutomation(
            await PageTestHarness.OpenAsync<LoginPageView, LoginPageViewModel>(
                _ => Task.CompletedTask));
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
        await _e.LoginAsync("admin", "admin");

        _e.Vm.ValidationErrors.Should().BeEmpty();
    }

}
