using System.Net.Http.Json;
using UmlAiGenApi.Models;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.Integration;

public class UsersApiTests : IntegrationApiTests
{
    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task GetAll()
    {
        var response = await Client.GetAsync("/api/users");

        response.EnsureSuccessStatusCode();
    }

    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Create()
    {
        var response = await Client.PostAsJsonAsync("/api/users", new User
        {
            Login = "alice",
            Password = "secret",
            Role = "User"
        });

        response.EnsureSuccessStatusCode();
    }

    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Update()
    {
        var dave = new DefaultSeeder().Users.Single(u => u.Login == "dave");

        var response = await Client.PutAsJsonAsync("/api/users", new User
        {
            Id = dave.Id,
            Login = "bobby",
            Password = "",
            Role = "Admin"
        });

        response.EnsureSuccessStatusCode();
    }

    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Delete()
    {
        var erin = new DefaultSeeder().Users.Single(u => u.Login == "erin");

        var response = await Client.DeleteAsync($"/api/users/{erin.Id}");

        response.EnsureSuccessStatusCode();
    }
}