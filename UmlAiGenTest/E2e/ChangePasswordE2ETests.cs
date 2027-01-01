using Avalonia.Headless.NUnit;
using FluentAssertions;
using UmlAiGen.Automation;
using UmlAiGen.ViewModels.ChangePassword;
using UmlAiGen.Views.ChangePassword;
using UmlAiGenTest.E2e.Infrastructure;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class ChangePasswordE2ETests
{
    
    private ChangePasswordComponentAutomation _e = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        _e = new ChangePasswordComponentAutomation(
            await PageTestHarness.OpenAsync<ChangePasswordPageView, ChangePasswordPageViewModel>(
                _ => Task.CompletedTask));
    }

    [TearDown]
    public void TearDown()
    {
        PageTestHarness.TeardownMocks();
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Change_password_shows_success()
    {
        await _e.ChangePasswordAsync("admin", "newpass12", "newpass12");

        _e.Vm.ValidationErrors.Should().BeEmpty();
    }

}
