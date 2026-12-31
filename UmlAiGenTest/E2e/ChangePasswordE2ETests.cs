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
    
    private ApplicationAutomation _e = null!;
    private ComponentAutomation<ChangePasswordPageView, ChangePasswordPageViewModel> _page = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        var session = await PageTestHarness.OpenAsync<ChangePasswordPageView, ChangePasswordPageViewModel>(_ => Task.CompletedTask);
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
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Change_password_shows_success()
    {
        await _page.Fill(new BindingPathSelector<ChangePasswordPageViewModel>(TextBox.TextProperty, vm => vm.OldPassword), "admin");
        await _page.Fill(new BindingPathSelector<ChangePasswordPageViewModel>(TextBox.TextProperty, vm => vm.NewPassword), "newpass12");
        await _page.Fill(new BindingPathSelector<ChangePasswordPageViewModel>(TextBox.TextProperty, vm => vm.ConfirmNewPassword), "newpass12");
        await _e.ClearCommandLog();
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.ChangePasswordCommand)));
        await _page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Ok"));
        });
        await _e.WaitForCommand<ChangePasswordPageViewModel>(x => x.ChangePasswordCommand);
    }

}
