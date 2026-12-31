using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.NUnit;
using FluentAssertions;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Sdk.Extensions;
using UmlAiGen.Services;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.ViewModels.TodoList;
using UmlAiGen.Views.Dialogs;
using UmlAiGen.Views.TodoList;
using UmlAiGenTest.E2e.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class TodoListE2ETests
{
    
    private ApplicationAutomation<TodoListPageView, TodoListPageViewModel> _e = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        _e = await PageTestHarness.OpenAsync<TodoListPageView, TodoListPageViewModel>(
            e => e.WaitForCommand(x => x.LoadCommand));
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
    public async Task Show()
    {
        var items = await _e.Page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Create()
    {
        await _e.Page.ClickCommand(x => x.NewCommand);
        await _e.Page.UseDialog<DialogTodoListEditView, DialogTodoListEditViewModel>(async d =>
        {
            await d.Fill(x => x.Name, "Shopping");
            await d.Fill(x => x.Description, "Groceries");
            await _e.ClearCommandLog();
            await d.ClickCommand(x => x.SaveCommand);
        });
        await _e.WaitForCommand(x => x.NewCommand);

        var items = await _e.Page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length + 1);
        items.Should().Contain(x => x.Name == "Shopping");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Edit()
    {
        var original = DefaultSeeder.TodoLists[0];
        await _e.Page.SelectRow(x => x.Items, x => x.Id == original.Id);
        await _e.Page.ClickCommand(x => x.EditCommand);
        await _e.Page.UseDialog<DialogTodoListEditView, DialogTodoListEditViewModel>(async d =>
        {
            await d.Fill(x => x.Name, "Updated");
            await d.Fill(x => x.Description, "After");
            await _e.ClearCommandLog();
            await d.ClickCommand(x => x.SaveCommand);
        });
        await _e.WaitForCommand(x => x.EditCommand);

        var items = await _e.Page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().ContainSingle(x =>
            x.Id == original.Id && x.Name == "Updated" && x.Description == "After");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Delete()
    {
        var original = DefaultSeeder.TodoLists[0];
        await _e.Page.SelectRow(x => x.Items, x => x.Id == original.Id);
        await _e.Page.ClickCommand(x => x.DeleteCommand);
        await _e.Page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Delete"));
        });
        await _e.WaitForCommand(x => x.DeleteCommand);

        var items = await _e.Page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length - 1);
        items.Should().NotContain(x => x.Id == original.Id);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task GroupByName()
    {
        await _e.Page.Click(new PropertySelector(HeaderedContentControl.HeaderProperty, h => h is "GroupByName"));
        await _e.Page.ClickCommand(x => x.GroupByNameCommand);
        await _e.Page.UseDialog<DialogGroupByNameView, DialogGroupByNameViewModel>(async d =>
        {
            await _e.ClearCommandLog();
            await d.ClickCommand(x => x.RunCommand);
        });
        await _e.WaitForCommand(x => x.GroupByNameCommand);

        var items = await _e.Page.Items<GroupByNameOutputDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.GroupByNameResults));
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
    }

}
