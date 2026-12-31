using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.NUnit;
using FluentAssertions;
using UmlAiGen.Sdk.Automation;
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
    
    private ApplicationAutomation _e = null!;
    private ComponentAutomation<TodoListPageView, TodoListPageViewModel> _page = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        var session = await PageTestHarness.OpenAsync<TodoListPageView, TodoListPageViewModel>(
            e => e.WaitForCommand<TodoListPageViewModel>(x => x.LoadCommand));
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
    public async Task Show()
    {
        var items = await _page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Create()
    {
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.NewCommand)));
        await _page.UseDialog<DialogTodoListEditView, DialogTodoListEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogTodoListEditViewModel>(TextBox.TextProperty, vm => vm.Name), "Shopping");
            await d.Fill(new BindingPathSelector<DialogTodoListEditViewModel>(TextBox.TextProperty, vm => vm.Description), "Groceries");
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand<TodoListPageViewModel>(x => x.NewCommand);

        var items = await _page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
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
        await _page.SelectRow<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), x => x.Id == original.Id);
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.EditCommand)));
        await _page.UseDialog<DialogTodoListEditView, DialogTodoListEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogTodoListEditViewModel>(TextBox.TextProperty, vm => vm.Name), "Updated");
            await d.Fill(new BindingPathSelector<DialogTodoListEditViewModel>(TextBox.TextProperty, vm => vm.Description), "After");
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand<TodoListPageViewModel>(x => x.EditCommand);

        var items = await _page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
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
        await _page.SelectRow<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), x => x.Id == original.Id);
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.DeleteCommand)));
        await _page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Delete"));
        });
        await _e.WaitForCommand<TodoListPageViewModel>(x => x.DeleteCommand);

        var items = await _page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length - 1);
        items.Should().NotContain(x => x.Id == original.Id);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task GroupByName()
    {
        await _page.Click(new PropertySelector(HeaderedContentControl.HeaderProperty, h => h is "GroupByName"));
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.GroupByNameCommand)));
        await _page.UseDialog<DialogGroupByNameView, DialogGroupByNameViewModel>(async d =>
        {
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.RunCommand)));
        });
        await _e.WaitForCommand<TodoListPageViewModel>(x => x.GroupByNameCommand);

        var items = await _page.Items<GroupByNameOutputDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.GroupByNameResults));
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
    }

}
