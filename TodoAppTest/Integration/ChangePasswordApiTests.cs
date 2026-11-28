using System.Net.Http.Json;
using TodoAppTest.Integration.Infrastructure;

namespace TodoAppTest.Integration;

public class ChangePasswordApiTests : IntegrationApiTests
{
    [Test]
    [Property("Seeder", "TodoAppTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task ChangePassword()
    {
        var response = await Client.PostAsJsonAsync("/api/users/change-password", new
        {
            oldPassword = "admin",
            newPassword = "newpass12",
            confirmNewPassword = "newpass12"
        });

        response.EnsureSuccessStatusCode();
    }
}