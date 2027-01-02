using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UmlAiGen.Infrastructure;
using UmlAiGen.Services;

namespace UmlAiGen.ViewModels.Dialogs;

public class DialogButton(string label, ButtonResult result)
{
    public string Label { get; set; } = label;

    public ButtonResult Result { get; set; } = result;
}

public sealed partial class DialogNotificationViewModel : ObservableObject, IDialogAware, ICloseableDialog
{
    [ObservableProperty] public partial ObservableCollection<DialogButton> Buttons { get; set; } = [];

    [ObservableProperty] public partial IReadOnlyList<string> Errors { get; set; } = [];

    [ObservableProperty] public partial bool HasErrors { get; set; }

    [ObservableProperty] public partial string Message { get; set; } = string.Empty;

    [ObservableProperty] public partial string Title { get; set; } = string.Empty;

    public DialogNotificationViewModel(CommandFactory commandFactory)
    {
        RequestClose = default!;
        ClickButtonCommand = commandFactory.Create<ButtonResult>(ClickButton, nameof(DialogNotificationViewModel),
            nameof(ClickButtonCommand), false);
    }

    public event EventHandler<object>? CloseRequested;

    public IRelayCommand<ButtonResult> ClickButtonCommand { get; }

    public DialogCloseListener RequestClose { get; }

    public bool CanCloseDialog() => true;

    public void OnDialogClosed()
    {
    }

    public void OnDialogOpened(IDialogParameters parameters)
    {
        Title = parameters.GetValue<string>("title");

        Message = string.Empty;
        if (parameters.ContainsKey("message"))
            Message = parameters.GetValue<string>("message");

        Errors = [];
        if (parameters.ContainsKey("errors"))
            Errors = [.. parameters.GetValue<IEnumerable<string>>("errors")];

        HasErrors = Errors.Count > 0;
        Buttons = [.. parameters.GetValue<IEnumerable<DialogButton>>("buttons")];
    }

    private void ClickButton(ButtonResult result) => CloseDialog(new DialogResult(result));

    private void CloseDialog(IDialogResult result) => CloseRequested?.Invoke(this, result);
}
