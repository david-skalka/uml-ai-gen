using CommunityToolkit.Mvvm.ComponentModel;
using UmlAiGen.Infrastructure;
using UmlAiGen.Services;

namespace UmlAiGen.ViewModels.Dialogs;

public sealed class DialogLoadingViewModel : ObservableObject, IDialogAware, ICloseableDialog
{
    private readonly IDisposable _closeSubscription;

    public DialogLoadingViewModel(MessageBus messageBus)
    {
        RequestClose = default!;
        _closeSubscription = messageBus.Listen<CloseLoadingMessage>()
            .Subscribe(_ => CloseDialog(new DialogResult(ButtonResult.OK)));
    }

    public event EventHandler<object>? CloseRequested;

    public DialogCloseListener RequestClose { get; }

    public bool CanCloseDialog() => true;

    public void OnDialogClosed() => _closeSubscription.Dispose();

    public void OnDialogOpened(IDialogParameters parameters)
    {
    }

    private void CloseDialog(IDialogResult result) => CloseRequested?.Invoke(this, result);
}
