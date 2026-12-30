namespace UmlAiGenTest.Integration;

public class GalleryApiTests : IntegrationApiTests
{
    [Test]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task GetAll()
    {
        var response = await Client.GetAsync("/api/gallery");

        response.EnsureSuccessStatusCode();
    }
}
