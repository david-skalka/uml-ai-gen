using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoApp.Infrastructure;
using TodoApp.Services;
using TodoApp.ViewModels.Dialogs;
using TodoApp.Views.TodoList;

namespace TodoApp.ViewModels.TodoList;

public partial class TodoListPageViewModel : ObservableObject, INavigationAware
{
    private readonly ITodoAppApi _api;
    private readonly AppOverlayDialogService _dialogService;

    [ObservableProperty] private TodoListDto? _selectedItem;

    public TodoListPageViewModel(
        ITodoAppApi api,
        AppOverlayDialogService dialogService,
        CommandFactory commandFactory)
    {
        _api = api;
        _dialogService = dialogService;

        var ui = AvaloniaScheduler.Instance;
        var canEditOrDelete = this.ObservePropertyNotNull(x => x.SelectedItem);

        NewCommand = commandFactory.CreateFromTask(NewAsync, nameof(TodoListPageViewModel), nameof(NewCommand), ui);
        EditCommand = commandFactory.CreateFromTask(EditAsync, nameof(TodoListPageViewModel), nameof(EditCommand),
            canEditOrDelete, ui);
        DeleteCommand = commandFactory.CreateFromTask(DeleteAsync, nameof(TodoListPageViewModel),
            nameof(DeleteCommand), canEditOrDelete, ui);
        GroupByNameCommand = commandFactory.CreateFromTask(GroupByNameAsync, nameof(TodoListPageViewModel),
            nameof(GroupByNameCommand), ui);
    }

    public ObservableCollection<TodoListDto> Items { get; } = [];

    public ObservableCollection<GroupByNameOutputDto> GroupByNameResults { get; } = [];

    public IAsyncRelayCommand NewCommand { get; }

    public IAsyncRelayCommand EditCommand { get; }

    public IAsyncRelayCommand DeleteCommand { get; }

    public IAsyncRelayCommand GroupByNameCommand { get; }

    public void OnNavigatedTo(NavigationContext navigationContext) => _ = LoadAsync();

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    private async Task LoadAsync()
    {
        var items = await _api.TodoListsGetAllAsync();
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
        await _dialogService.ShowAsync<DialogTodoListEditView, DialogTodoListEditViewModel>(
            new DialogParameters
            {
                { "item", new TodoListDto { Id = 0, Name = string.Empty, Description = string.Empty } }
            });
        await LoadAsync();
    }

    private async Task EditAsync()
    {
        await _dialogService.ShowAsync<DialogTodoListEditView, DialogTodoListEditViewModel>(
            new DialogParameters { { "item", SelectedItem! } });
        await LoadAsync();
    }

    private async Task DeleteAsync()
    {
        var item = SelectedItem;
        var confirm = await _dialogService.ShowNotificationAsync(
            "Delete Todo List",
            $"Delete \"{item!.Name}\"?",
            [
                new DialogButton("Cancel", ButtonResult.Cancel),
                new DialogButton("Delete", ButtonResult.OK)
            ]);

        if (confirm.Result != ButtonResult.OK)
            return;

        await _api.TodoListsDeleteAsync(item.Id);
        await LoadAsync();
    }

    private async Task GroupByNameAsync()
    {
        var dialogResult = await _dialogService.ShowAsync<DialogGroupByNameView, DialogGroupByNameViewModel>(
            new DialogParameters { { "includeArchived", false } });

        if (dialogResult.Result != ButtonResult.OK)
            return;

        var results = dialogResult.Parameters.GetValue<ObservableCollection<GroupByNameOutputDto>>("results");

        GroupByNameResults.Clear();
        foreach (var result in results)
            GroupByNameResults.Add(result);
    }
}