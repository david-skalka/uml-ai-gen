using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Sdk.Extensions;
using UmlAiGen.Services;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.ViewModels.TodoList;
using UmlAiGen.Views.Dialogs;
using UmlAiGen.Views.TodoList;

namespace UmlAiGen.Automation;

[AutomationView(typeof(TodoListPageView))]
public sealed class TodoComponentAutomation(
    ComponentAutomation<TodoListPageView, TodoListPageViewModel> page)
{
    public Task<IReadOnlyList<TodoListDto>> List() =>
        page.Items(x => x.Items);

    public Task<IReadOnlyList<GroupByNameOutputDto>> ListGroupedByName() =>
        page.Items(x => x.GroupByNameResults);

    public async Task CreateAsync(string name, string description)
    {
        await page.ClickCommand(x => x.NewCommand);
        await page.UseDialog<DialogTodoListEditView, DialogTodoListEditViewModel>(async d =>
        {
            await d.Fill(x => x.Name, name);
            await d.Fill(x => x.Description, description);
            await d.ClickCommand(x => x.SaveCommand);
        });
        await page.WaitForCommand(x => x.NewCommand);
    }

    public async Task EditAsync(int id, string name, string description)
    {
        await page.SelectRow(x => x.Items, x => x.Id == id);
        await page.ClickCommand(x => x.EditCommand);
        await page.UseDialog<DialogTodoListEditView, DialogTodoListEditViewModel>(async d =>
        {
            if (name != "")
                await d.Fill(x => x.Name, name);
            if (description != "")
                await d.Fill(x => x.Description, description);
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

    public async Task GroupByNameAsync(bool includeArchived)
    {
        await page.Click(new PropertySelector(HeaderedContentControl.HeaderProperty, h => h is "GroupByName"));
        await page.ClickCommand(x => x.GroupByNameCommand);
        await page.UseDialog<DialogGroupByNameView, DialogGroupByNameViewModel>(async d =>
        {
            if (includeArchived)
                await d.Click(new BindingPathSelector<DialogGroupByNameViewModel>(
                    ToggleButton.IsCheckedProperty,
                    vm => vm.IncludeArchived));
            await d.ClickCommand(x => x.RunCommand);
        });
        await page.WaitForCommand(x => x.GroupByNameCommand);
    }
}
