using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoApp.Infrastructure;
using TodoApp.Services;
using TodoApp.ViewModels.Dialogs;
using TodoApp.Views.Users;

namespace TodoApp.ViewModels.Users;

public partial class UsersPageViewModel : ObservableObject, INavigationAware
{
    private readonly ITodoAppApi _api;
    private readonly AppOverlayDialogService _dialogService;

    [ObservableProperty] private UserDto _selectedItem = null!;

    public UsersPageViewModel(
        ITodoAppApi api,
        AppOverlayDialogService dialogService,
        CommandFactory commandFactory)
    {
        _api = api;
        _dialogService = dialogService;

        var ui = AvaloniaScheduler.Instance;
        var canEditOrDelete = this.ObservePropertyNotNull(x => x.SelectedItem);

        LoadCommand = commandFactory.CreateFromTask(LoadAsync, nameof(UsersPageViewModel), nameof(LoadCommand));
        NewCommand = commandFactory.CreateFromTask(NewAsync, nameof(UsersPageViewModel), nameof(NewCommand), false);
        EditCommand = commandFactory.CreateFromTask(EditAsync, nameof(UsersPageViewModel), nameof(EditCommand),
            canEditOrDelete, ui, false);
        DeleteCommand = commandFactory.CreateFromTask(DeleteAsync, nameof(UsersPageViewModel), nameof(DeleteCommand),
            canEditOrDelete, ui);
    }

    public ObservableCollection<UserDto> Items { get; } = [];

    public IAsyncRelayCommand LoadCommand { get; }

    public IAsyncRelayCommand NewCommand { get; }

    public IAsyncRelayCommand EditCommand { get; }

    public IAsyncRelayCommand DeleteCommand { get; }

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        LoadCommand.Execute(null);
    }

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    private async Task LoadAsync()
    {
        var items = await _api.UsersGetAllAsync();
        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            SelectedItem = null!;
            Items.Clear();
            foreach (var item in items)
                Items.Add(item);
        });
    }

    private async Task NewAsync()
    {
        await _dialogService.ShowAsync<DialogUserEditView, DialogUserEditViewModel>(
            new DialogParameters
            {
                { "item", new UserDto { Id = 0, Login = string.Empty, Role = AppRoles.User, Password = string.Empty } }
            });
        await LoadCommand.ExecuteAsync(null);
    }

    private async Task EditAsync()
    {
        await _dialogService.ShowAsync<DialogUserEditView, DialogUserEditViewModel>(
            new DialogParameters { { "item", SelectedItem } });
        await LoadCommand.ExecuteAsync(null);
    }

    private async Task DeleteAsync()
    {
        var item = SelectedItem;
        var confirm = await _dialogService.ShowNotificationAsync(
            "Delete User",
            $"Delete \"{item.Login}\"?",
            [
                new DialogButton("Cancel", ButtonResult.Cancel),
                new DialogButton("Delete", ButtonResult.OK)
            ]);

        if (confirm.Result != ButtonResult.OK)
            return;

        await _api.UsersDeleteAsync(item.Id);
        await LoadCommand.ExecuteAsync(null);
    }
}