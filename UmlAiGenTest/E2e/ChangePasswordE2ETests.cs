using Avalonia.Controls;
using Avalonia.Headless.NUnit;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.ViewModels.ChangePassword;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.Views.ChangePassword;
using UmlAiGen.Views.Dialogs;
using UmlAiGenTest.E2e.Infrastructure;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class ChangePasswordE2ETests
{
    
    private ApplicationAutomation<ChangePasswordPageView, ChangePasswordPageViewModel> _e = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        _e = await PageTestHarness.OpenAsync<ChangePasswordPageView, ChangePasswordPageViewModel>(_ => Task.CompletedTask);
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
        await _e.Page.Fill(new BindingPathSelector<ChangePasswordPageViewModel>(TextBox.TextProperty, vm => vm.OldPassword), "admin");
        await _e.Page.Fill(new BindingPathSelector<ChangePasswordPageViewModel>(TextBox.TextProperty, vm => vm.NewPassword), "newpass12");
        await _e.Page.Fill(new BindingPathSelector<ChangePasswordPageViewModel>(TextBox.TextProperty, vm => vm.ConfirmNewPassword), "newpass12");
        await _e.ClearCommandLog();
        await _e.Page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _e.Page.Vm.ChangePasswordCommand)));
        await _e.Page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Ok"));
        });
        await _e.WaitForCommand(x => x.ChangePasswordCommand);
    }

}
