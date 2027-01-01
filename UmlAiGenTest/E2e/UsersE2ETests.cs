using Avalonia.Headless.NUnit;
using FluentAssertions;
using UmlAiGen.Automation;
using UmlAiGen.Services;
using UmlAiGen.ViewModels.Users;
using UmlAiGen.Views.Users;
using UmlAiGenTest.E2e.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class UsersE2ETests
{
    
    private UsersComponentAutomation _e = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        _e = new UsersComponentAutomation(
            await PageTestHarness.OpenAsync<UsersPageView, UsersPageViewModel>(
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
    public async Task List_users()
    {
        var users = await _e.List();
        users.Should().HaveCount(new DefaultSeeder().Users.Length);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Create_user()
    {
        await _e.CreateAsync("alice", "secret", AppRoles.User);

        var users = await _e.List();
        users.Should().Contain(u => u.Login == "alice");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Update_user()
    {
        var original = new DefaultSeeder().Users.Single(u => u.Login == "dave");
        await _e.EditAsync(original.Id, "davey", "", AppRoles.Admin);

        var users = await _e.List();
        users.Should().Contain(u => u.Login == "davey");
        users.Should().NotContain(u => u.Login == "dave");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Delete_user()
    {
        var original = new DefaultSeeder().Users.Single(u => u.Login == "erin");
        await _e.DeleteAsync(original.Id);

        var users = await _e.List();
        users.Should().NotContain(u => u.Login == "erin");
    }

}
