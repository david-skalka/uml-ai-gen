using Avalonia.Controls;
using FluentAssertions;
using TodoApp.Services;
using TodoApp.ViewModels.Alarm;
using TodoApp.ViewModels.Dialogs;
using TodoApp.Views.Alarm;
using TodoApp.Views.Dialogs;
using TodoAppTest.E2e.Infrastructure;
using TodoAppTest.Integration.Seeders;

namespace TodoAppTest.E2e;

[NonParallelizable]
public class AlarmE2ETests
{
    E2EFlow _e = null!;

    [SetUp]
    public void SetUp()
    {
        _e = E2EFlow.New()
            .Seeder<DefaultSeeder>()
            .MockApiUser("admin", "Admin")
            .Identity("admin", "Admin")
            .BeginSession();
    }

    [TearDown]
    public async Task TearDown() => await _e.DisposeAsync();

    [Test]
    public Task Show() => _e.Run<AlarmPageView, AlarmPageViewModel>(async page =>
    {
        await E2EEventually.Assert(async () =>
        {
            var items = await page.Items<AlarmDto>(vm => vm.Items);
            items.Should().HaveCount(DefaultSeeder.Alarms.Length);
        });
    });

    [Test]
    public Task Create() => _e.Run<AlarmPageView, AlarmPageViewModel>(async page =>
    {
        await E2EEventually.Assert(async () =>
            (await page.Items<AlarmDto>(vm => vm.Items)).Should().HaveCount(DefaultSeeder.Alarms.Length));

        await page.Click(vm => vm.NewCommand);
        await _e.UseDialog<DialogAlarmEditView, DialogAlarmEditViewModel>(async d =>
        {
            await d.Fill(vm => vm.AlarmTitle, "Morning run");
            await d.Fill(vm => vm.Time, "2026-05-24 07:30");
            await _e.ClearCommandLog();
            await d.Click(vm => vm.SaveCommand);
        });
        await _e.WaitForCommand<AlarmPageViewModel>(x => x.NewCommand);

        await E2EEventually.Assert(async () =>
        {
            var items = await page.Items<AlarmDto>(vm => vm.Items);
            items.Should().HaveCount(DefaultSeeder.Alarms.Length + 1);
        });
    });

    [Test]
    public Task Edit() => _e.Run<AlarmPageView, AlarmPageViewModel>(async page =>
    {
        var original = DefaultSeeder.Alarms[0];
        await E2EEventually.Assert(async () =>
            (await page.Items<AlarmDto>(vm => vm.Items)).Should().HaveCount(DefaultSeeder.Alarms.Length));

        await page.SelectRow<AlarmDto>(vm => vm.Items, x => x.Id == original.Id);
        await page.Click(vm => vm.EditCommand);
        await _e.UseDialog<DialogAlarmEditView, DialogAlarmEditViewModel>(async d =>
        {
            await d.Fill(vm => vm.AlarmTitle, "Updated");
            await d.Fill(vm => vm.Time, "2026-05-23 09:00");
            await _e.ClearCommandLog();
            await d.Click(vm => vm.SaveCommand);
        });
        await _e.WaitForCommand<AlarmPageViewModel>(x => x.EditCommand);

        await E2EEventually.Assert(async () =>
        {
            var items = await page.Items<AlarmDto>(vm => vm.Items);
            items.Should().ContainSingle(x => x.Id == original.Id && x.Title == "Updated");
        });
    });

    [Test]
    public Task Delete() => _e.Run<AlarmPageView, AlarmPageViewModel>(async page =>
    {
        var original = DefaultSeeder.Alarms[0];
        await E2EEventually.Assert(async () =>
            (await page.Items<AlarmDto>(vm => vm.Items)).Should().HaveCount(DefaultSeeder.Alarms.Length));

        await page.SelectRow<AlarmDto>(vm => vm.Items, x => x.Id == original.Id);
        await page.Click(vm => vm.DeleteCommand);
        await _e.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await _e.ClearCommandLog();
            await d.Click<Button>(b => (b.Content as string) == "Delete");
        });
        await _e.WaitForCommand<AlarmPageViewModel>(x => x.DeleteCommand);

        await E2EEventually.Assert(async () =>
        {
            var items = await page.Items<AlarmDto>(vm => vm.Items);
            items.Should().HaveCount(DefaultSeeder.Alarms.Length - 1);
            items.Should().NotContain(x => x.Id == original.Id);
        });
    });
}
