using Avalonia.Headless;
using UmlAiGenTest.E2e.Infrastructure;

namespace UmlAiGenTest.E2e;

[SetUpFixture]
[NonParallelizable]
public sealed class E2ESetUpFixture
{
    internal static HeadlessUnitTestSession Session { get; private set; } = null!;

    [OneTimeSetUp]
    public void StartSession() =>
        Session = HeadlessUnitTestSession.StartNew(typeof(E2EAppBuilder));

    [OneTimeTearDown]
    public void StopSession()
    {
        Session.Dispose();
        Session = null!;
    }
}
