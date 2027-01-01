using Avalonia.Headless.NUnit;
using FluentAssertions;
using UmlAiGen.Automation;
using UmlAiGen.ViewModels.TodoList;
using UmlAiGen.Views.TodoList;
using UmlAiGenTest.E2e.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class TodoListE2ETests
{
    
    private TodoComponentAutomation _e = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        _e = new TodoComponentAutomation(
            await PageTestHarness.OpenAsync<TodoListPageView, TodoListPageViewModel>(
                page => page.WaitForCommand(x => x.LoadCommand)));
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
        var items = await _e.List();
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Create()
    {
        await _e.CreateAsync("Shopping", "Groceries");

        var items = await _e.List();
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
        await _e.EditAsync(original.Id, "Updated", "After");

        var items = await _e.List();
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
        await _e.DeleteAsync(original.Id);

        var items = await _e.List();
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length - 1);
        items.Should().NotContain(x => x.Id == original.Id);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task GroupByName()
    {
        await _e.GroupByNameAsync(false);

        var items = await _e.ListGroupedByName();
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
    }

}
