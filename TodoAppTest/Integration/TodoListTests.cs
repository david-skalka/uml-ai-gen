using System.Net.Http.Json;
using TodoAppApi.Models;
using TodoAppTest.Integration.Infrastructure;
using TodoAppTest.Integration.Seeders;

namespace TodoAppTest.Integration;

public class TodoListTests : IntegrationApiTests
{
    [Test]
    [Property("Seeder", "TodoAppTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task GetAll()
    {
        var response = await Client.GetAsync("/api/todo-lists");

        response.EnsureSuccessStatusCode();
    }

    [Test]
    [Property("Seeder", "TodoAppTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Create()
    {
        var response = await Client.PostAsJsonAsync("/api/todo-lists", new TodoList
        {
            Name = "Work",
            Description = "Work tasks"
        });

        response.EnsureSuccessStatusCode();
    }

    [Test]
    [Property("Seeder", "TodoAppTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Update()
    {
        var response = await Client.PutAsJsonAsync("/api/todo-lists", new TodoList
        {
            Id = 1,
            Name = "Updated",
            Description = "After"
        });

        response.EnsureSuccessStatusCode();
    }

    [Test]
    [Property("Seeder", "TodoAppTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Delete()
    {
        var response = await Client.DeleteAsync("/api/todo-lists/1");

        response.EnsureSuccessStatusCode();
    }

    [Test]
    [Property("Seeder", "TodoAppTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task GroupByName()
    {
        var response = await Client.PostAsJsonAsync("/api/todo-lists/group-by-name", new GroupByNameInput
        {
            IncludeArchived = false
        });

        response.EnsureSuccessStatusCode();
    }

}