using System.Net.Http.Json;

namespace UmlAiGenTest.Integration;

public class ChangePasswordApiTests : IntegrationApiTests
{
    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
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