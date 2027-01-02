using Avalonia.Controls;
using UmlAiGen.Sdk.Automation;
using UmlAiGen.Sdk.Extensions;
using UmlAiGen.Services;
using UmlAiGen.ViewModels.Alarm;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.Views.Alarm;
using UmlAiGen.Views.Dialogs;

namespace UmlAiGen.Automation;

[AutomationView(typeof(AlarmPageView))]
public sealed class AlarmComponentAutomation(
    ComponentAutomation<AlarmPageView, AlarmPageViewModel> page)
{
    public Task<IReadOnlyList<AlarmDto>> List() =>
        page.Items(x => x.Items);

    public async Task CreateAsync(string title, string time)
    {
        await page.ClickCommand(x => x.NewCommand);
        await page.UseDialog<DialogAlarmEditView, DialogAlarmEditViewModel>(async d =>
        {
            await d.Fill(x => x.AlarmTitle, title);
            if (time != "")
                await d.Fill(x => x.Time, time);
            await d.ClickCommand(x => x.SaveCommand);
        });
        await page.WaitForCommand(x => x.NewCommand);
    }

    public async Task EditAsync(int id, string title, string time)
    {
        await page.SelectRow(x => x.Items, x => x.Id == id);
        await page.ClickCommand(x => x.EditCommand);
        await page.UseDialog<DialogAlarmEditView, DialogAlarmEditViewModel>(async d =>
        {
            if (title != "")
                await d.Fill(x => x.AlarmTitle, title);
            if (time != "")
                await d.Fill(x => x.Time, time);
            await d.ClickCommand(x => x.SaveCommand);
        });
        await page.WaitForCommand(x => x.EditCommand);
    }

    public async Task DeleteAsync(int id)
    {
        await page.SelectRow(x => x.Items, x => x.Id == id);
        await page.ClickCommand(x => x.DeleteCommand);
        await page.UseDialog<DialogNotificationView, DialogNotificationViewModel>(async d =>
        {
            await d.Click(new PropertySelector(ContentControl.ContentProperty, c => c is "Delete"));
        });
        await page.WaitForCommand(x => x.DeleteCommand);
    }
}
