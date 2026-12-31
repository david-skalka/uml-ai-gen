using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.NUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using UmlAiGen;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Services;
using UmlAiGen.ViewModels.Alarm;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.Views.Alarm;
using UmlAiGen.Views.Dialogs;
using UmlAiGenApi;
using UmlAiGenTest.E2e.Infrastructure;
using static UmlAiGen.Sdk.Extensions.ObservableExtensions;
using UmlAiGenTest.Integration.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class AlarmE2ETests
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1859:Use concrete types when possible for improved performance")]
    private ApplicationAutomation _e = null!;
    private ComponentAutomation<AlarmPageView, AlarmPageViewModel> _page = null!;

    [SetUp]
    public async Task SetUp()
    {
        MockSetup();
        var app = (E2EApp)Application.Current!;
        _e = new ApplicationAutomation(app.Container.Resolve<AutomationLoggerProvider>());
        OpenShell(app);
        app.Container.Resolve<IdentityService>().Set("e2e-token", "admin", "Admin");
        app.Container.Resolve<IRegionManager>()
            .RequestNavigate(RegionNames.ContentRegion, nameof(AlarmPageView));
        var root = app.Root;
        await WaitUntilAsync(
            async _ => await Dispatcher.UIThread.InvokeAsync(() => root.GetVisualDescendants().OfType<AlarmPageView>().Any()),
            TimeSpan.FromMilliseconds(50),
            TimeSpan.FromSeconds(10),
            () => new TimeoutException("Timed out waiting for AlarmPageView."));
        var control = root.GetVisualDescendants().OfType<AlarmPageView>().Single();
        await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Loaded);
        await _e.WaitForCommand<AlarmPageViewModel>(x => x.LoadCommand);
        _page = new ComponentAutomation<AlarmPageView, AlarmPageViewModel>(control);
    }

    [TearDown]
    public void TearDown()
    {
        MockTeardown();
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Show()
    {
        var items = await _page.Items<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.Alarms.Length);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Create()
    {
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.NewCommand)));
        await _page.UseDialog<DialogAlarmEditView, DialogAlarmEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogAlarmEditViewModel>(TextBox.TextProperty, vm => vm.AlarmTitle), "Morning run");
            await d.Fill(new BindingPathSelector<DialogAlarmEditViewModel>(TextBox.TextProperty, vm => vm.Time), "2026-05-24 07:30");
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand<AlarmPageViewModel>(x => x.NewCommand);

        var items = await _page.Items<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.Alarms.Length + 1);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Edit()
    {
        var original = DefaultSeeder.Alarms[0];
        await _page.SelectRow<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), x => x.Id == original.Id);
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.EditCommand)));
        await _page.UseDialog<DialogAlarmEditView, DialogAlarmEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogAlarmEditViewModel>(TextBox.TextProperty, vm => vm.AlarmTitle), "Updated");
            await d.Fill(new BindingPathSelector<DialogAlarmEditViewModel>(TextBox.TextProperty, vm => vm.Time), "2026-05-23 09:00");
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand<AlarmPageViewModel>(x => x.EditCommand);

        var items = await _page.Items<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().ContainSingle(x => x.Id == original.Id && x.Title == "Updated");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Delete()
    {
        var original = DefaultSeeder.Alarms[0];
        await _page.SelectRow<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), x => x.Id == original.Id);
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.DeleteCommand)));
        await _page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Delete"));
        });
        await _e.WaitForCommand<AlarmPageViewModel>(x => x.DeleteCommand);

        var items = await _page.Items<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.Alarms.Length - 1);
        items.Should().NotContain(x => x.Id == original.Id);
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
