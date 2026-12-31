using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.NUnit;
using FluentAssertions;
using UmlAiGen.Sdk.Automation;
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
    
    private ApplicationAutomation _e = null!;
    private ComponentAutomation<UsersPageView, UsersPageViewModel> _page = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        var session = await PageTestHarness.OpenAsync<UsersPageView, UsersPageViewModel>(
            e => e.WaitForCommand<UsersPageViewModel>(x => x.LoadCommand));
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
    public async Task List_users()
    {
        var users = await _page.Items<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        users.Should().HaveCount(new DefaultSeeder().Users.Length);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Create_user()
    {
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.NewCommand)));
        await _page.UseDialog<DialogUserEditView, DialogUserEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogUserEditViewModel>(TextBox.TextProperty, vm => vm.LoginName), "alice");
            await d.Fill(new BindingPathSelector<DialogUserEditViewModel>(TextBox.TextProperty, vm => vm.Password), "secret");
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand<UsersPageViewModel>(x => x.NewCommand);

        var users = await _page.Items<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        users.Should().Contain(u => u.Login == "alice");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Update_user()
    {
        await _page.SelectRow<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), u => u.Login == "dave");
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.EditCommand)));
        await _page.UseDialog<DialogUserEditView, DialogUserEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogUserEditViewModel>(TextBox.TextProperty, vm => vm.LoginName), "davey");
            await d.Select(new BindingPathSelector<DialogUserEditViewModel>(SelectingItemsControl.SelectedItemProperty, vm => vm.Role), AppRoles.Admin);
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand<UsersPageViewModel>(x => x.EditCommand);

        var users = await _page.Items<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        users.Should().Contain(u => u.Login == "davey");
        users.Should().NotContain(u => u.Login == "dave");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Delete_user()
    {
        await _page.SelectRow<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), u => u.Login == "erin");
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.DeleteCommand)));
        await _page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Delete"));
        });
        await _e.WaitForCommand<UsersPageViewModel>(x => x.DeleteCommand);

        var users = await _page.Items<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        users.Should().NotContain(u => u.Login == "erin");
    }

}
