using Avalonia.Controls;
using TodoApp.ViewModels.Login;
using TodoApp.Views.Home;
using TodoApp.Views.Login;
using TodoAppTest.E2e.Infrastructure;
using TodoAppTest.Integration.Seeders;

namespace TodoAppTest.E2e;

[NonParallelizable]
public class LoginE2ETests
{
    E2EFlow _e = null!;

    [SetUp]
    public void SetUp()
    {
        _e = E2EFlow.New()
            .Seeder<DefaultSeeder>()
            .BeginSession();
    }

    [TearDown]
    public async Task TearDown() => await _e.DisposeAsync();

    [Test]
    public Task Login_navigates_home() => _e.Run<LoginPageView, LoginPageViewModel>(async page =>
    {
        await page.Fill(vm => vm.LoginName, "admin");
        await page.Fill(vm => vm.Password, "admin");
        await _e.ClearCommandLog();
        await page.Click(vm => vm.LoginCommand);
        await _e.WaitForCommand<LoginPageViewModel>(x => x.LoginCommand);
        await _e.Find<HomePageView>();
        await _e.Find<TextBlock>(t => t.Text == "Welcome");
    });
}
