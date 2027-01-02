using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Sdk.Extensions;
using UmlAiGen.Services;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.ViewModels.Users;
using UmlAiGen.Views.Dialogs;
using UmlAiGen.Views.Users;

namespace UmlAiGen.Automation;

[AutomationView(typeof(UsersPageView))]
public sealed class UsersComponentAutomation(
    ComponentAutomation<UsersPageView, UsersPageViewModel> page)
{
    public Task<IReadOnlyList<UserDto>> List() =>
        page.Items(x => x.Items);

    public async Task CreateAsync(string login, string password, string role)
    {
        await page.ClickCommand(x => x.NewCommand);
        await page.UseDialog<DialogUserEditView, DialogUserEditViewModel>(async d =>
        {
            await d.Fill(x => x.LoginName, login);
            await d.Fill(x => x.Password, password);
            await d.Select(new BindingPathSelector<DialogUserEditViewModel>(
                SelectingItemsControl.SelectedItemProperty,
                vm => vm.Role), role);
            await d.ClickCommand(x => x.SaveCommand);
        });
        await page.WaitForCommand(x => x.NewCommand);
    }

    public async Task EditAsync(int id, string login, string password, string role)
    {
        await page.SelectRow(x => x.Items, x => x.Id == id);
        await page.ClickCommand(x => x.EditCommand);
        await page.UseDialog<DialogUserEditView, DialogUserEditViewModel>(async d =>
        {
            if (login != "")
                await d.Fill(x => x.LoginName, login);
            if (password != "")
                await d.Fill(x => x.Password, password);
            if (role != "")
                await d.Select(new BindingPathSelector<DialogUserEditViewModel>(
                    SelectingItemsControl.SelectedItemProperty,
                    vm => vm.Role), role);
            await d.ClickCommand(x => x.SaveCommand);
        });
        await page.WaitForCommand(x => x.EditCommand);
    }

    public async Task DeleteAsync(int id)
    {
        await page.SelectRow(x => x.Items, x => x.Id == id);
        await page.ClickCommand(x => x.DeleteCommand);
        await page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Delete"));
        });
        await page.WaitForCommand(x => x.DeleteCommand);
    }
}
