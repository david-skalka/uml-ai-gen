using System.Net.Http.Json;
using UmlAiGenApi.Models;

namespace UmlAiGenTest.Integration;

public class AlarmTests : IntegrationApiTests
{
    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task GetAll()
    {
        var response = await Client.GetAsync("/api/alarms");

        response.EnsureSuccessStatusCode();
    }

    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Create()
    {
        var time = new DateTime(2026, 5, 23, 8, 0, 0, DateTimeKind.Utc);
        var response = await Client.PostAsJsonAsync("/api/alarms", new Alarm
        {
            Title = "Wake up",
            Time = time
        });

        response.EnsureSuccessStatusCode();
    }

    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Update()
    {
        var updatedTime = new DateTime(2026, 5, 23, 9, 0, 0, DateTimeKind.Utc);
        var response = await Client.PutAsJsonAsync("/api/alarms", new Alarm
        {
            Id = 1,
            Title = "Updated",
            Time = updatedTime
        });

        response.EnsureSuccessStatusCode();
    }

    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Delete()
    {
        var response = await Client.DeleteAsync("/api/alarms/1");

        response.EnsureSuccessStatusCode();
    }
}