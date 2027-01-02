using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UmlAiGen.Infrastructure;
using UmlAiGen.Services;

namespace UmlAiGen.ViewModels.TodoList;

public sealed partial class DialogGroupByNameViewModel : DialogViewModelBase
{
    private readonly IUmlAiGenApi _api;

    [ObservableProperty] public partial bool IncludeArchived { get; set; }

    public DialogGroupByNameViewModel(
        IUmlAiGenApi api,
        CommandFactory commandFactory)
    {
        _api = api;

        RunCommand = commandFactory.CreateFromTask(RunAsync, nameof(DialogGroupByNameViewModel),
            nameof(RunCommand));
        CancelCommand = commandFactory.Create(Cancel, nameof(DialogGroupByNameViewModel),
            nameof(CancelCommand), false);
    }

    public IAsyncRelayCommand RunCommand { get; }

    public IRelayCommand CancelCommand { get; }

    public override void OnDialogOpened(IDialogParameters parameters)
    {
        IncludeArchived = parameters.GetValue<bool>("includeArchived");
    }

    private async Task RunAsync()
    {
        var results = await _api.TodoListsGroupByNameAsync(new GroupByNameInputDto
        {
            IncludeArchived = IncludeArchived
        });

        var result = new DialogResult(ButtonResult.OK);
        result.Parameters.Add("results", new ObservableCollection<GroupByNameOutputDto>(results));
        CloseDialog(result);
    }

    private void Cancel()
    {
        CloseDialog(new DialogResult(ButtonResult.Cancel));
    }
}