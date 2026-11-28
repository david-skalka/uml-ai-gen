using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoApp.Infrastructure;
using TodoApp.Services;
using TodoApp.ViewModels.Dialogs;
using TodoApp.Views.Alarm;

namespace TodoApp.ViewModels.Alarm;

public partial class AlarmPageViewModel : ObservableObject, INavigationAware
{
    private readonly ITodoAppApi _api;
    private readonly AppOverlayDialogService _dialogService;

    [ObservableProperty] private AlarmDto? _selectedItem;

    public AlarmPageViewModel(
        ITodoAppApi api,
        AppOverlayDialogService dialogService,
        CommandFactory commandFactory)
    {
        _api = api;
        _dialogService = dialogService;

        var ui = AvaloniaScheduler.Instance;
        var canEditOrDelete = this.ObservePropertyNotNull(x => x.SelectedItem);

        LoadCommand = commandFactory.CreateFromTask(LoadAsync, nameof(AlarmPageViewModel), nameof(LoadCommand));
        NewCommand = commandFactory.CreateFromTask(NewAsync, nameof(AlarmPageViewModel), nameof(NewCommand), false);
        EditCommand = commandFactory.CreateFromTask(EditAsync, nameof(AlarmPageViewModel), nameof(EditCommand),
            canEditOrDelete, ui, false);
        DeleteCommand = commandFactory.CreateFromTask(DeleteAsync, nameof(AlarmPageViewModel), nameof(DeleteCommand),
            canEditOrDelete, ui);
    }

    public ObservableCollection<AlarmDto> Items { get; } = [];

    public IAsyncRelayCommand LoadCommand { get; }

    public IAsyncRelayCommand NewCommand { get; }

    public IAsyncRelayCommand EditCommand { get; }

    public IAsyncRelayCommand DeleteCommand { get; }

    public void OnNavigatedTo(NavigationContext navigationContext) => LoadCommand.Execute(null);

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    private async Task LoadAsync()
    {
        var items = await _api.AlarmsGetAllAsync();
        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            SelectedItem = null;
            Items.Clear();
            foreach (var item in items)
                Items.Add(item);
        });
    }

    private async Task NewAsync()
    {
        await _dialogService.ShowAsync<DialogAlarmEditView, DialogAlarmEditViewModel>(
            new DialogParameters
            {
                { "item", new AlarmDto { Id = 0, Title = string.Empty, Time = DateTimeOffset.Now } }
            });
        await LoadCommand.ExecuteAsync(null);
    }

    private async Task EditAsync()
    {
        await _dialogService.ShowAsync<DialogAlarmEditView, DialogAlarmEditViewModel>(
            new DialogParameters { { "item", SelectedItem! } });
        await LoadCommand.ExecuteAsync(null);
    }

    private async Task DeleteAsync()
    {
        var item = SelectedItem;
        var confirm = await _dialogService.ShowNotificationAsync(
            "Delete Alarm",
            $"Delete \"{item!.Title}\"?",
            [
                new DialogButton("Cancel", ButtonResult.Cancel),
                new DialogButton("Delete", ButtonResult.OK)
            ]);

        if (confirm.Result != ButtonResult.OK)
            return;

        await _api.AlarmsDeleteAsync(item.Id);
        await LoadCommand.ExecuteAsync(null);
    }
}
