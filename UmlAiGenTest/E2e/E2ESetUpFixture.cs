using Avalonia.Headless;
using Microsoft.AspNetCore.Mvc.Testing;
using UmlAiGenApi;
using UmlAiGenTest.E2e.Infrastructure;
using UmlAiGenTest.Integration.Infrastructure;

namespace UmlAiGenTest.E2e;

[SetUpFixture]
[NonParallelizable]
public sealed class E2ESetUpFixture
{
    private static HeadlessUnitTestSession Session { get; set; } = null!;
    internal static CustomWebApplicationFactory<Program> ApiFactory { get; private set; } = null!;
    internal static HttpClient Client { get; private set; } = null!;

    [OneTimeSetUp]
    public void StartSession()
    {
        ApiFactory = new CustomWebApplicationFactory<Program>();
        Client = ApiFactory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        Session = HeadlessUnitTestSession.GetOrStartForAssembly(typeof(E2EAppBuilder).Assembly);
    }

    [OneTimeTearDown]
    public void StopSession()
    {
        Session.Dispose();
        Session = null!;
        Client.Dispose();
        ApiFactory.Dispose();
    }
}
