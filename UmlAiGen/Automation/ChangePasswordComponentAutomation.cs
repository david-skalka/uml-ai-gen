using Avalonia.Controls;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Sdk.Extensions;
using UmlAiGen.ViewModels.ChangePassword;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.Views.ChangePassword;
using UmlAiGen.Views.Dialogs;

namespace UmlAiGen.Automation;

[AutomationView(typeof(ChangePasswordPageView))]
public sealed class ChangePasswordComponentAutomation(
    ComponentAutomation<ChangePasswordPageView, ChangePasswordPageViewModel> page)
{
    public ChangePasswordPageViewModel Vm => page.Vm;

    public async Task ChangePasswordAsync(
        string oldPassword,
        string newPassword,
        string confirmPassword)
    {
        await page.Fill(x => x.OldPassword, oldPassword);
        await page.Fill(x => x.NewPassword, newPassword);
        await page.Fill(x => x.ConfirmNewPassword, confirmPassword);
        await page.ClickCommand(x => x.ChangePasswordCommand);
        await page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Ok"));
        });
        await page.WaitForCommand(x => x.ChangePasswordCommand);
    }
}
