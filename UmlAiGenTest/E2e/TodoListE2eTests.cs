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
using UmlAiGen.ViewModels.TodoList;
using UmlAiGen.Views.Dialogs;
using UmlAiGen.Views.TodoList;
using UmlAiGenApi;
using UmlAiGenTest.E2e.Infrastructure;
using static UmlAiGen.Sdk.Extensions.ObservableExtensions;
using UmlAiGenTest.Integration.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class TodoListE2ETests
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1859:Use concrete types when possible for improved performance")]
    private ApplicationAutomation _e = null!;
    private ComponentAutomation<TodoListPageView, TodoListPageViewModel> _page = null!;

    [SetUp]
    public async Task SetUp()
    {
        MockSetup();
        var app = (E2EApp)Application.Current!;
        _e = new ApplicationAutomation(app.Container.Resolve<AutomationLoggerProvider>());
        OpenShell(app);
        app.Container.Resolve<IdentityService>().Set("e2e-token", "admin", "Admin");
        app.Container.Resolve<IRegionManager>()
            .RequestNavigate(RegionNames.ContentRegion, nameof(TodoListPageView));
        var root = app.Root;
        await WaitUntilAsync(
            async _ => await Dispatcher.UIThread.InvokeAsync(() => root.GetVisualDescendants().OfType<TodoListPageView>().Any()),
            TimeSpan.FromMilliseconds(50),
            TimeSpan.FromSeconds(10),
            () => new TimeoutException("Timed out waiting for TodoListPageView."));
        var control = root.GetVisualDescendants().OfType<TodoListPageView>().Single();
        await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Loaded);
        await _e.WaitForCommand<TodoListPageViewModel>(x => x.LoadCommand);
        _page = new ComponentAutomation<TodoListPageView, TodoListPageViewModel>(control);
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
        var items = await _page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Create()
    {
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.NewCommand)));
        await _page.UseDialog<DialogTodoListEditView, DialogTodoListEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogTodoListEditViewModel>(TextBox.TextProperty, vm => vm.Name), "Shopping");
            await d.Fill(new BindingPathSelector<DialogTodoListEditViewModel>(TextBox.TextProperty, vm => vm.Description), "Groceries");
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand<TodoListPageViewModel>(x => x.NewCommand);

        var items = await _page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length + 1);
        items.Should().Contain(x => x.Name == "Shopping");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Edit()
    {
        var original = DefaultSeeder.TodoLists[0];
        await _page.SelectRow<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), x => x.Id == original.Id);
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.EditCommand)));
        await _page.UseDialog<DialogTodoListEditView, DialogTodoListEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogTodoListEditViewModel>(TextBox.TextProperty, vm => vm.Name), "Updated");
            await d.Fill(new BindingPathSelector<DialogTodoListEditViewModel>(TextBox.TextProperty, vm => vm.Description), "After");
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand<TodoListPageViewModel>(x => x.EditCommand);

        var items = await _page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().ContainSingle(x =>
            x.Id == original.Id && x.Name == "Updated" && x.Description == "After");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task Delete()
    {
        var original = DefaultSeeder.TodoLists[0];
        await _page.SelectRow<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), x => x.Id == original.Id);
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.DeleteCommand)));
        await _page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Delete"));
        });
        await _e.WaitForCommand<TodoListPageViewModel>(x => x.DeleteCommand);

        var items = await _page.Items<TodoListDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length - 1);
        items.Should().NotContain(x => x.Id == original.Id);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    public async Task GroupByName()
    {
        await _page.Click(new PropertySelector(HeaderedContentControl.HeaderProperty, h => h is "GroupByName"));
        await _page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _page.Vm.GroupByNameCommand)));
        await _page.UseDialog<DialogGroupByNameView, DialogGroupByNameViewModel>(async d =>
        {
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.RunCommand)));
        });
        await _e.WaitForCommand<TodoListPageViewModel>(x => x.GroupByNameCommand);

        var items = await _page.Items<GroupByNameOutputDto>(new BindingPathSelector<TodoListPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.GroupByNameResults));
        items.Should().HaveCount(DefaultSeeder.TodoLists.Length);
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
