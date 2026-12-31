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
    
    private ApplicationAutomation<AlarmPageView, AlarmPageViewModel> _e = null!;

    [SetUp]
    public async Task SetUp()
    {
        PageTestHarness.SetupMocks();
        _e = await PageTestHarness.OpenAsync<AlarmPageView, AlarmPageViewModel>(
            e => e.WaitForCommand(x => x.LoadCommand));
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
        var items = await _e.Page.Items<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.Alarms.Length);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Create()
    {
        await _e.Page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _e.Page.Vm.NewCommand)));
        await _e.Page.UseDialog<DialogAlarmEditView, DialogAlarmEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogAlarmEditViewModel>(TextBox.TextProperty, vm => vm.AlarmTitle), "Morning run");
            await d.Fill(new BindingPathSelector<DialogAlarmEditViewModel>(TextBox.TextProperty, vm => vm.Time), "2026-05-24 07:30");
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand(x => x.NewCommand);

        var items = await _e.Page.Items<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.Alarms.Length + 1);
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Edit()
    {
        var original = DefaultSeeder.Alarms[0];
        await _e.Page.SelectRow<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), x => x.Id == original.Id);
        await _e.Page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _e.Page.Vm.EditCommand)));
        await _e.Page.UseDialog<DialogAlarmEditView, DialogAlarmEditViewModel>(async d =>
        {
            await d.Fill(new BindingPathSelector<DialogAlarmEditViewModel>(TextBox.TextProperty, vm => vm.AlarmTitle), "Updated");
            await d.Fill(new BindingPathSelector<DialogAlarmEditViewModel>(TextBox.TextProperty, vm => vm.Time), "2026-05-23 09:00");
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, d.Vm.SaveCommand)));
        });
        await _e.WaitForCommand(x => x.EditCommand);

        var items = await _e.Page.Items<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().ContainSingle(x => x.Id == original.Id && x.Title == "Updated");
    }

    [AvaloniaTest]
    [Property("Seeder", "UmlAiGenTest.Integration.Seeders.DefaultSeeder")]
    [Property("MockApiUser", "admin;Admin")]
    [Property("MockAppUser", "admin;Admin")]
    public async Task Delete()
    {
        var original = DefaultSeeder.Alarms[0];
        await _e.Page.SelectRow<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items), x => x.Id == original.Id);
        await _e.Page.Click(new PropertySelector(Button.CommandProperty, c => ReferenceEquals(c, _e.Page.Vm.DeleteCommand)));
        await _e.Page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await _e.ClearCommandLog();
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Delete"));
        });
        await _e.WaitForCommand(x => x.DeleteCommand);

        var items = await _e.Page.Items<AlarmDto>(new BindingPathSelector<AlarmPageViewModel>(DataGrid.ItemsSourceProperty, vm => vm.Items));
        items.Should().HaveCount(DefaultSeeder.Alarms.Length - 1);
        items.Should().NotContain(x => x.Id == original.Id);
    }

}
