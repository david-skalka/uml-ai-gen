using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UmlAiGen.Infrastructure;
using UmlAiGen.Services;
using Refit;

namespace UmlAiGen.ViewModels.TodoList;

public sealed partial class DialogTodoListEditViewModel : DialogViewModelBase
{
    private readonly IUmlAiGenApi _api;

    [ObservableProperty] public partial string Description { get; set; } = string.Empty;

    private int _id;

    [ObservableProperty] public partial string Name { get; set; } = string.Empty;

    [ObservableProperty] public partial IReadOnlyList<string> ValidationErrors { get; set; } = [];

    public DialogTodoListEditViewModel(
        IUmlAiGenApi api,
        CommandFactory commandFactory)
    {
        _api = api;

        SaveCommand = commandFactory.CreateFromTask(SaveAsync, nameof(DialogTodoListEditViewModel),
            nameof(SaveCommand));
        CancelCommand = commandFactory.Create(Cancel, nameof(DialogTodoListEditViewModel),
            nameof(CancelCommand), false);
    }

    public IAsyncRelayCommand SaveCommand { get; }

    public IRelayCommand CancelCommand { get; }

    public override void OnDialogOpened(IDialogParameters parameters)
    {
        var item = parameters.GetValue<TodoListDto>("item");

        _id = item.Id;

        Name = item.Name;

        Description = item.Description;

        ValidationErrors = [];
    }

    private async Task SaveAsync()
    {
        ValidationErrors = [];

        try
        {
            var result = new DialogResult(ButtonResult.OK);

            var trimmedName = Name.Trim();

            var trimmedDescription = Description.Trim();

            if (_id == 0)
            {
                var created = await _api.TodoListsCreateAsync(new TodoListDto
                {
                    Name = trimmedName, Description = trimmedDescription
                });

                result.Parameters.Add("item", created);
            }
            else
            {
                var updated = await _api.TodoListsUpdateAsync(new TodoListDto
                {
                    Id = _id, Name = trimmedName, Description = trimmedDescription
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