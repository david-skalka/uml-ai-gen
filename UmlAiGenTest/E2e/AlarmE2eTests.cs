using Avalonia.Headless.NUnit;
using FluentAssertions;
using UmlAiGen.Automation;
using UmlAiGen.ViewModels.Alarm;
using UmlAiGen.Views.Alarm;
using UmlAiGenTest.E2e.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class AlarmE2ETests
{
    
    private AlarmComponentAutomation _e = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        _e = new AlarmComponentAutomation(
            await PageTestHarness.OpenAsync<AlarmPageView, AlarmPageViewModel>(
                page => page.WaitForCommand(x => x.LoadCommand)));
    }

    [TearDown]
    public void TearDown()
    {
        PageTestHarness.TeardownMocks();
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Show()
    {
        var items = await _e.List();
        items.Should().HaveCount(DefaultSeeder.Alarms.Length);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Create()
    {
        await _e.CreateAsync("Morning run", "2026-05-24 07:30");

        var items = await _e.List();
        items.Should().HaveCount(DefaultSeeder.Alarms.Length + 1);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Edit()
    {
        var original = DefaultSeeder.Alarms[0];
        await _e.EditAsync(original.Id, "Updated", "2026-05-23 09:00");

        var items = await _e.List();
        items.Should().ContainSingle(x => x.Id == original.Id && x.Title == "Updated");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Delete()
    {
        var original = DefaultSeeder.Alarms[0];
        await _e.DeleteAsync(original.Id);

        var items = await _e.List();
        items.Should().HaveCount(DefaultSeeder.Alarms.Length - 1);
        items.Should().NotContain(x => x.Id == original.Id);
    }

}
