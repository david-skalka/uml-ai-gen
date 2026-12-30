using Avalonia.Controls;
using FluentAssertions;
using UmlAiGen.Services;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.ViewModels.Users;
using UmlAiGen.Views.Dialogs;
using UmlAiGen.Views.Users;
using UmlAiGenTest.E2e.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class UsersE2ETests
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
    public Task List_users() => _e.Run<UsersPageView, UsersPageViewModel>(
        x => x.LoadCommand,
        async page =>
        {
            var users = await page.Items<UserDto>(vm => vm.Items);
            users.Should().HaveCount(new DefaultSeeder().Users.Length);
        });

    [Test]
    public Task Create_user() => _e.Run<UsersPageView, UsersPageViewModel>(
        x => x.LoadCommand,
        async page =>
        {
            await page.Click(vm => vm.NewCommand);
            await _e.UseDialog<DialogUserEditView, DialogUserEditViewModel>(async d =>
            {
                await d.Fill(vm => vm.LoginName, "alice");
                await d.Fill(vm => vm.Password, "secret");
                await _e.ClearCommandLog();
                await d.Click(vm => vm.SaveCommand);
            });
            await _e.WaitForCommand<UsersPageViewModel>(x => x.NewCommand);

            var users = await page.Items<UserDto>(vm => vm.Items);
            users.Should().Contain(u => u.Login == "alice");
        });

    [Test]
    public Task Update_user() => _e.Run<UsersPageView, UsersPageViewModel>(
        x => x.LoadCommand,
        async page =>
        {
            await page.SelectRow<UserDto>(vm => vm.Items, u => u.Login == "dave");
            await page.Click(vm => vm.EditCommand);
            await _e.UseDialog<DialogUserEditView, DialogUserEditViewModel>(async d =>
            {
                await d.Fill(vm => vm.LoginName, "davey");
                await d.Select(vm => vm.Role, AppRoles.Admin);
                await _e.ClearCommandLog();
                await d.Click(vm => vm.SaveCommand);
            });
            await _e.WaitForCommand<UsersPageViewModel>(x => x.EditCommand);

            var users = await page.Items<UserDto>(vm => vm.Items);
            users.Should().Contain(u => u.Login == "davey");
            users.Should().NotContain(u => u.Login == "dave");
        });

    [Test]
    public Task Delete_user() => _e.Run<UsersPageView, UsersPageViewModel>(
        x => x.LoadCommand,
        async page =>
        {
            await page.SelectRow<UserDto>(vm => vm.Items, u => u.Login == "erin");
            await page.Click(vm => vm.DeleteCommand);
            await _e.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
            {
                await _e.ClearCommandLog();
                await d.Click<Button>(b => (b.Content as string) == "Delete");
            });
            await _e.WaitForCommand<UsersPageViewModel>(x => x.DeleteCommand);

            var users = await page.Items<UserDto>(vm => vm.Items);
            users.Should().NotContain(u => u.Login == "erin");
        });
}
