using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UmlAiGen.Infrastructure;
using UmlAiGen.Services;
using Refit;

namespace UmlAiGen.ViewModels.Alarm;

public sealed partial class DialogAlarmEditViewModel : DialogViewModelBase
{
    private readonly IUmlAiGenApi _api;

    [ObservableProperty] public partial string AlarmTitle { get; set; } = string.Empty;

    private int _id;

    [ObservableProperty] public partial DateTimeOffset Time { get; set; }

    [ObservableProperty] public partial IReadOnlyList<string> ValidationErrors { get; set; } = [];

    public DialogAlarmEditViewModel(
        IUmlAiGenApi api,
        CommandFactory commandFactory)
    {
        _api = api;
        SaveCommand = commandFactory.CreateFromTask(SaveAsync, nameof(DialogAlarmEditViewModel),
            nameof(SaveCommand));
        CancelCommand = commandFactory.Create(Cancel, nameof(DialogAlarmEditViewModel),
            nameof(CancelCommand), false);
    }

    public IAsyncRelayCommand SaveCommand { get; }

    public IRelayCommand CancelCommand { get; }

    public override void OnDialogOpened(IDialogParameters parameters)
    {
        var item = parameters.GetValue<AlarmDto>("item");
        _id = item.Id;
        AlarmTitle = item.Title;
        Time = item.Time!.Value;
        ValidationErrors = [];
    }

    private async Task SaveAsync()
    {
        ValidationErrors = [];

        try
        {
            var result = new DialogResult(ButtonResult.OK);
            var trimmedTitle = AlarmTitle.Trim();

            if (_id == 0)
            {
                var created = await _api.AlarmsCreateAsync(new AlarmDto { Title = trimmedTitle, Time = Time });
                result.Parameters.Add("item", created);
            }
            else
            {
                var updated = await _api.AlarmsUpdateAsync(new AlarmDto
                {
                    Id = _id, Title = trimmedTitle, Time = Time
                });
                result.Parameters.Add("item", updated);
            }

            CloseDialog(result);
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            ValidationErrors = ex.Get400Error();
        }
    }

    private void Cancel()
    {
        CloseDialog(new DialogResult(ButtonResult.Cancel));
    }
}