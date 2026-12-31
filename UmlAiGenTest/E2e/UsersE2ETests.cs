using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.NUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using UmlAiGen;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Services;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.ViewModels.Users;
using UmlAiGen.Views.Dialogs;
using UmlAiGen.Views.Users;
using UmlAiGenApi;
using UmlAiGenTest.E2e.Infrastructure;
using static UmlAiGen.Sdk.Extensions.ObservableExtensions;
using UmlAiGenTest.Integration.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class UsersE2ETests
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1859:Use concrete types when possible for improved performance")]
    private ApplicationAutomation _e = null!;
    private ComponentAutomation<UsersPageView, UsersPageViewModel> _page = null!;

    [SetUp]
    public async Task SetUp()
    {
        MockSetup();
        var app = (E2EApp)Application.Current!;
        _e = new ApplicationAutomation(app.Container.Resolve<AutomationLoggerProvider>());
        OpenShell(app);
        app.Container.Resolve<IdentityService>().Set("e2e-token", "admin", "Admin");
        app.Container.Resolve<IRegionManager>()
            .RequestNavigate(RegionNames.ContentRegion, nameof(UsersPageView));
        var root = app.Root;
        await WaitUntilAsync(
            async _ => await Dispatcher.UIThread.InvokeAsync(() => root.GetVisualDescendants().OfType<UsersPageView>().Any()),
            TimeSpan.FromMilliseconds(50),
            TimeSpan.FromSeconds(10),
            () => new TimeoutException("Timed out waiting for UsersPageView."));
        var control = root.GetVisualDescendants().OfType<UsersPageView>().Single();
        await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Loaded);
        await _e.WaitForCommand<UsersPageViewModel>(x => x.LoadCommand);
        _page = new ComponentAutomation<UsersPageView, UsersPageViewModel>(control);
    }

    [TearDown]
    public void TearDown()
    {
        MockTeardown();
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task List_users()
    {
        var users = await _page.Items<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        users.Should().HaveCount(new DefaultSeeder().Users.Length);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Create_user()
    {
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.NewCommand)));
        await _page.UseDialog<DialogUserEditView, DialogUserEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogUserEditViewModel>(TextBox.TextProperty, vm => vm.LoginName), "alice");
            await d.Fill(new BindingPathSelector<DialogUserEditViewModel>(TextBox.TextProperty, vm => vm.Password), "secret");
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand<UsersPageViewModel>(x => x.NewCommand);

        var users = await _page.Items<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        users.Should().Contain(u => u.Login == "alice");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Update_user()
    {
        await _page.SelectRow<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), u => u.Login == "dave");
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.EditCommand)));
        await _page.UseDialog<DialogUserEditView, DialogUserEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogUserEditViewModel>(TextBox.TextProperty, vm => vm.LoginName), "davey");
            await d.Select(new BindingPathSelector<DialogUserEditViewModel>(SelectingItemsControl.SelectedItemProperty, vm => vm.Role), AppRoles.Admin);
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand<UsersPageViewModel>(x => x.EditCommand);

        var users = await _page.Items<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        users.Should().Contain(u => u.Login == "davey");
        users.Should().NotContain(u => u.Login == "dave");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Delete_user()
    {
        await _page.SelectRow<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), u => u.Login == "erin");
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.DeleteCommand)));
        await _page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Delete"));
        });
        await _e.WaitForCommand<UsersPageViewModel>(x => x.DeleteCommand);

        var users = await _page.Items<UserDto>(new BindingPathSelector<UsersPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        users.Should().NotContain(u => u.Login == "erin");
    }

    private static void MockSetup()
    {
        if (TestContext.CurrentContext.Test.Properties.Get("Seeder") is string seeder)
        {
            var seederInstance = (ISeeder)Activator.CreateInstance(Type.GetType(seeder)!)!;
            var db = E2ESetUpFixture.ApiFactory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>();
            seederInstance.Clear(db);
            seederInstance.Seed(db);
        }

        if (TestContext.CurrentContext.Test.Properties.Get("MockApiUser") is not string userInfo)
            return;

        var parts = userInfo.Split(';');
        E2ESetUpFixture.ApiFactory.Services.GetRequiredService<TestAuthHandlerUserProvider>()
            .SetUser(parts[0], parts[1].Split(','));
    }

    private static void MockTeardown()
    {
        E2ESetUpFixture.ApiFactory.Services.GetRequiredService<TestAuthHandlerUserProvider>().SetUser("", []);

        if (TestContext.CurrentContext.Test.Properties.Get("Seeder") is not string seeder)
            return;

        var seederInstance = (ISeeder)Activator.CreateInstance(Type.GetType(seeder)!)!;
        seederInstance.Clear(
            E2ESetUpFixture.ApiFactory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }

    private static void OpenShell(E2EApp app)
    {
        if (app.Shell is Window shellWindow)
        {
            shellWindow.Width = 1024;
            shellWindow.Height = 768;
            if (!shellWindow.IsVisible)
                shellWindow.Show();
        }
        else
        {
            new Window { Width = 1024, Height = 768, Content = app.Shell }.Show();
        }
    }

}
