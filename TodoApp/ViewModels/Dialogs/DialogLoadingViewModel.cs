using CommunityToolkit.Mvvm.ComponentModel;
using Irihi.Avalonia.Shared.Contracts;
using TodoApp.Infrastructure;

namespace TodoApp.ViewModels.Dialogs;

public sealed class DialogLoadingViewModel : ObservableObject, IDialogAware, IDialogContext
{
    private readonly IDisposable _closeSubscription;
    private EventHandler<object?>? _dialogRequestClose;

    public DialogLoadingViewModel(MessageBus messageBus)
    {
        RequestClose = default!;
        _closeSubscription = messageBus.Listen<CloseLoadingMessage>()
            .Subscribe(_ => CloseDialog(new DialogResult(ButtonResult.OK)));
    }

    public DialogCloseListener RequestClose { get; }

    public bool CanCloseDialog() => true;

    public void OnDialogClosed() => _closeSubscription.Dispose();

    public void OnDialogOpened(IDialogParameters parameters)
    {
    }

    event EventHandler<object?>? IDialogContext.RequestClose
    {
        add => _dialogRequestClose += value;
        remove => _dialogRequestClose -= value;
    }

    public void Close() => CloseDialog(new DialogResult(ButtonResult.Cancel));

    private void CloseDialog(IDialogResult result) => _dialogRequestClose?.Invoke(this, result);
}
