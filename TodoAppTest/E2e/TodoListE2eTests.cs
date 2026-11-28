using Avalonia.Headless.NUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using FluentAssertions;
using TodoApp.Services;
using TodoApp.ViewModels.TodoList;
using TodoApp.Views.Dialogs;
using TodoApp.Views.TodoList;
using TodoAppTest.E2e.Utils;
using TodoAppTest.E2e.Utils.ControlsExtensions;
using TodoAppTest.Integration.Seeders;

namespace TodoAppTest.E2e;

[Category("E2e")]
public class TodoListE2ETests : E2ETestBase
{
    [AvaloniaTest]
    [Property("Seeder", "TodoAppTest.Integration.Seeders.DefaultSeeder")]
    public void Show()
    {
        var page = MainWindow.GetVisualDescendants().OfType<TodoListPageView>().Single();
        var grid = page.TodoListsGrid;

        E2EEventually.Assert(() =>
            grid.ItemsSource.Cast<object>().Should().HaveCount(DefaultSeeder.TodoLists.Length));
    }

    [AvaloniaTest]
    [Property("Seeder", "TodoAppTest.Integration.Seeders.DefaultSeeder")]
    public void Create()
    {
        var page = MainWindow.GetVisualDescendants().OfType<TodoListPageView>().Single();

        page.NewButton.PerformClick();

        var edit = MainWindow.WaitForDialog<DialogTodoListEditView>().View;

        var editVm = (DialogTodoListEditViewModel)edit.DataContext!;
        editVm.Name = "Shopping";
        editVm.Description = "Groceries";
        Dispatcher.UIThread.RunJobs();

        edit.SaveButton.PerformClick();
        Dispatcher.UIThread.RunJobs();

        E2EEventually.Assert(() =>
        {
            var items = page.TodoListsGrid.ItemsSource!.Cast<TodoListDto>().ToArray();
            items.Should().HaveCount(DefaultSeeder.TodoLists.Length + 1);
        });
    }

    [AvaloniaTest]
    [Property("Seeder", "TodoAppTest.Integration.Seeders.DefaultSeeder")]
    public void Edit()
    {
        const string name = "Updated";
        const string description = "After";
        var original = DefaultSeeder.TodoLists[0];

        var page = MainWindow.GetVisualDescendants().OfType<TodoListPageView>().Single();
        var grid = page.TodoListsGrid;

        E2EEventually.Assert(() =>
            grid.ItemsSource.Cast<object>().Should().HaveCount(DefaultSeeder.TodoLists.Length));

        grid.SelectedItem = grid.ItemsSource!.Cast<TodoListDto>().Single(x => x.Id == original.Id);
        ((TodoListPageViewModel)page.DataContext!).SelectedItem = (TodoListDto)grid.SelectedItem;
        Dispatcher.UIThread.RunJobs();

        page.EditButton.PerformClick();

        var edit = MainWindow.WaitForDialog<DialogTodoListEditView>().View;

        var editVm = (DialogTodoListEditViewModel)edit.DataContext!;
        editVm.Name = name;
        editVm.Description = description;
        Dispatcher.UIThread.RunJobs();

        edit.SaveButton.PerformClick();
        Dispatcher.UIThread.RunJobs();

        E2EEventually.Assert(() =>
        {
            var items = grid.ItemsSource!.Cast<TodoListDto>().ToArray();
            items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
            items.Should().ContainSingle(x => x.Id == original.Id && x.Name == name && x.Description == description);
        });
    }

    [AvaloniaTest]
    [Property("Seeder", "TodoAppTest.Integration.Seeders.DefaultSeeder")]
    public void Delete()
    {
        var original = DefaultSeeder.TodoLists[0];

        var page = MainWindow.GetVisualDescendants().OfType<TodoListPageView>().Single();
        var grid = page.TodoListsGrid;

        E2EEventually.Assert(() =>
            grid.ItemsSource.Cast<object>().Should().HaveCount(DefaultSeeder.TodoLists.Length));

        grid.SelectedItem = grid.ItemsSource!.Cast<TodoListDto>().Single(x => x.Id == original.Id);
        ((TodoListPageViewModel)page.DataContext!).SelectedItem = (TodoListDto)grid.SelectedItem;
        Dispatcher.UIThread.RunJobs();

        page.DeleteButton.PerformClick();

        var confirm = MainWindow.WaitForDialog<DialogNotificationView>();
        confirm.View.FindByContent("Delete").PerformClick();

        E2EEventually.Assert(() =>
        {
            var items = grid.ItemsSource!.Cast<TodoListDto>().ToArray();
            items.Should().HaveCount(DefaultSeeder.TodoLists.Length - 1);
            items.Should().NotContain(x => x.Id == original.Id);
        });
    }

    [AvaloniaTest]
    [Property("Seeder", "TodoAppTest.Integration.Seeders.DefaultSeeder")]
    public void GroupByName()
    {
        var page = MainWindow.GetVisualDescendants().OfType<TodoListPageView>().Single();

        page.MainTabControl.SelectedItem = page.GroupByNameTab;
        Dispatcher.UIThread.RunJobs();

        page.GroupByNameRunButton.PerformClick();

        var dialog = MainWindow.WaitForDialog<DialogGroupByNameView>().View;
        dialog.RunButton.PerformClick();

        E2EEventually.Assert(() =>
        {
            var items = page.GroupByNameResultsGrid.ItemsSource!.Cast<GroupByNameOutputDto>().ToArray();
            items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
        });
    }
}
