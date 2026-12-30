using Avalonia.Controls;
using FluentAssertions;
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
    public Task Show() => _e.Run<TodoListPageView, TodoListPageViewModel>(
        x => x.LoadCommand,
        async page =>
        {
            var items = await page.Items<TodoListDto>(vm => vm.Items);
            items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
        });

    [Test]
    public Task Create() => _e.Run<TodoListPageView, TodoListPageViewModel>(
        x => x.LoadCommand,
        async page =>
        {
            await page.Click(vm => vm.NewCommand);
            await _e.UseDialog<DialogTodoListEditView, DialogTodoListEditViewModel>(async d =>
            {
                await d.Fill(vm => vm.Name, "Shopping");
                await d.Fill(vm => vm.Description, "Groceries");
                await _e.ClearCommandLog();
                await d.Click(vm => vm.SaveCommand);
            });
            await _e.WaitForCommand<TodoListPageViewModel>(x => x.NewCommand);

            var items = await page.Items<TodoListDto>(vm => vm.Items);
            items.Should().HaveCount(DefaultSeeder.TodoLists.Length + 1);
            items.Should().Contain(x => x.Name == "Shopping");
        });

    [Test]
    public Task Edit() => _e.Run<TodoListPageView, TodoListPageViewModel>(
        x => x.LoadCommand,
        async page =>
        {
            var original = DefaultSeeder.TodoLists[0];
            await page.SelectRow<TodoListDto>(vm => vm.Items, x => x.Id == original.Id);
            await page.Click(vm => vm.EditCommand);
            await _e.UseDialog<DialogTodoListEditView, DialogTodoListEditViewModel>(async d =>
            {
                await d.Fill(vm => vm.Name, "Updated");
                await d.Fill(vm => vm.Description, "After");
                await _e.ClearCommandLog();
                await d.Click(vm => vm.SaveCommand);
            });
            await _e.WaitForCommand<TodoListPageViewModel>(x => x.EditCommand);

            var items = await page.Items<TodoListDto>(vm => vm.Items);
            items.Should().ContainSingle(x =>
                x.Id == original.Id && x.Name == "Updated" && x.Description == "After");
        });

    [Test]
    public Task Delete() => _e.Run<TodoListPageView, TodoListPageViewModel>(
        x => x.LoadCommand,
        async page =>
        {
            var original = DefaultSeeder.TodoLists[0];
            await page.SelectRow<TodoListDto>(vm => vm.Items, x => x.Id == original.Id);
            await page.Click(vm => vm.DeleteCommand);
            await _e.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
            {
                await _e.ClearCommandLog();
                await d.Click<Button>(b => (b.Content as string) == "Delete");
            });
            await _e.WaitForCommand<TodoListPageViewModel>(x => x.DeleteCommand);

            var items = await page.Items<TodoListDto>(vm => vm.Items);
            items.Should().HaveCount(DefaultSeeder.TodoLists.Length - 1);
            items.Should().NotContain(x => x.Id == original.Id);
        });

    [Test]
    public Task GroupByName() => _e.Run<TodoListPageView, TodoListPageViewModel>(
        x => x.LoadCommand,
        async page =>
        {
            await page.Click<TabItem>(t => (t.Header as string) == "GroupByName");
            await page.Click(vm => vm.GroupByNameCommand);
            await _e.UseDialog<DialogGroupByNameView, DialogGroupByNameViewModel>(async d =>
            {
                await _e.ClearCommandLog();
                await d.Click(vm => vm.RunCommand);
            });
            await _e.WaitForCommand<TodoListPageViewModel>(x => x.GroupByNameCommand);

            var items = await page.Items<GroupByNameOutputDto>(vm => vm.GroupByNameResults);
            items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
        });
}
