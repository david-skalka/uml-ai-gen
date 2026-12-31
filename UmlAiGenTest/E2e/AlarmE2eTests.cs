using Avalonia.Controls;
using Avalonia.Headless.NUnit;
using FluentAssertions;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Services;
using UmlAiGen.ViewModels.Alarm;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.Views.Alarm;
using UmlAiGen.Views.Dialogs;
using UmlAiGenTest.E2e.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e;

[NonParallelizable]
public class AlarmE2ETests
{
    
    private ApplicationAutomation _e = null!;
    private ComponentAutomation<AlarmPageView, AlarmPageViewModel> _page = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        var session = await PageTestHarness.OpenAsync<AlarmPageView, AlarmPageViewModel>(
            e => e.WaitForCommand<AlarmPageViewModel>(x => x.LoadCommand));
        _e = session.Application;
        _page = session.Page;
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
        var items = await _page.Items<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.Alarms.Length);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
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
    [Property("MockAppUser", "admin;Admin")]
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
    [Property("MockAppUser", "admin;Admin")]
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

}
