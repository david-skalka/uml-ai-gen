using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using UmlAiGenApi;
using UmlAiGenTest.Integration.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.Integration;

[NonParallelizable]
public abstract class IntegrationApiTests
{
    protected readonly HttpClient Client;

    private readonly CustomWebApplicationFactory<Program> _factory = new();

    protected IntegrationApiTests()
    {
        Client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    [SetUp]
    public void MockSetup()
    {
        if (TestContext.CurrentContext.Test.Properties.Get("Seeder") is string seeder)
        {
            var seederInstance = (ISeeder)Activator.CreateInstance(Type.GetType(seeder)!)!;
            var db = _factory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>();
            seederInstance.Clear(db);
            seederInstance.Seed(db);
        }

        if (TestContext.CurrentContext.Test.Properties.Get("MockApiUser") is not string userInfo)
            return;

        var parts = userInfo.Split(';');
        _factory.Services.GetRequiredService<TestAuthHandlerUserProvider>()
            .SetUser(parts[0], parts[1].Split(','));
    }

    [TearDown]
    public void MockTeardown()
    {
        _factory.Services.GetRequiredService<TestAuthHandlerUserProvider>().SetUser("", []);

        if (TestContext.CurrentContext.Test.Properties.Get("Seeder") is not string seeder)
            return;

        var seederInstance = (ISeeder)Activator.CreateInstance(Type.GetType(seeder)!)!;
        seederInstance.Clear(
            _factory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }

    [OneTimeTearDown]
    public void Dispose()
    {
        Client.Dispose();
        _factory.Dispose();
    }
}