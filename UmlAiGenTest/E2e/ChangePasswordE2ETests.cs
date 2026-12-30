using Avalonia.Controls;
using UmlAiGen.ViewModels.ChangePassword;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.Views.ChangePassword;
using UmlAiGen.Views.Dialogs;
using UmlAiGenTest.E2e.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class ChangePasswordE2ETests
{
    E2EFlow _e = null!;

    [SetUp]
    public void SetUp()
    {
        _e = E2EFlow.New()
            .Seeder<DefaultSeeder>()
            .MockApiUser("admin", "Admin")
            .Identity("admin", "Admin")
            .BeginSession();
    }

    [TearDown]
    public async Task TearDown() => await _e.DisposeAsync();

    [Test]
    public Task Change_password_shows_success() => _e.Run<ChangePasswordPageView, ChangePasswordPageViewModel>(
        async page =>
        {
            await page.Fill(vm => vm.OldPassword, "admin");
            await page.Fill(vm => vm.NewPassword, "newpass12");
            await page.Fill(vm => vm.ConfirmNewPassword, "newpass12");
            await _e.ClearCommandLog();
            await page.Click(vm => vm.ChangePasswordCommand);
            await _e.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
            {
                await d.Click<Button>(b => (b.Content as string) == "Ok");
            });
            await _e.WaitForCommand<ChangePasswordPageViewModel>(x => x.ChangePasswordCommand);
        });
}
