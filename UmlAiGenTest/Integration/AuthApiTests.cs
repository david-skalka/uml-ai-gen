using System.Net.Http.Json;

namespace UmlAiGenTest.Integration;

public class AuthApiTests : IntegrationApiTests
{
    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    public async Task Login()
    {
        var response = await Client.PostAsJsonAsync("/api/Auth/login", new { login = "admin", password = "admin" });

        response.EnsureSuccessStatusCode();
    }

    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Me()
    {
        var response = await Client.GetAsync("/api/Auth/me");

        response.EnsureSuccessStatusCode();
    }
}