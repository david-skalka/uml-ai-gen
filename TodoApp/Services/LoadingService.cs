using TodoApp.Infrastructure;
using TodoApp.ViewModels.Dialogs;
using TodoApp.Views.Dialogs;

namespace TodoApp.Services;

/// <summary>
///     Shows <see cref="DialogLoadingView" /> through <see cref="AppOverlayDialogService" />.
///     <see cref="Show" /> is non-blocking; <see cref="Hide" /> closes via <see cref="CloseLoadingMessage" />.
///     Ref-counted so nested command wraps stay open until the outer one finishes.
/// </summary>
public sealed class LoadingService(AppOverlayDialogService dialogService, MessageBus messageBus)
{
    private readonly object _gate = new();
    private int _depth;

    public void Show()
    {
        lock (_gate)
        {
            if (++_depth != 1)
                return;
        }

        _ = dialogService.ShowAsync<DialogLoadingView, DialogLoadingViewModel>(
            new DialogParameters());
    }

    public void Hide()
    {
        lock (_gate)
        {
            if (_depth == 0)
                return;
            if (--_depth != 0)
                return;
        }

        messageBus.SendMessage(new CloseLoadingMessage());
    }

    public async Task RunInLoadingAsync(Func<Task> action)
    {
        Show();
        try
        {
            await action();
        }
        finally
        {
            Hide();
        }
    }

    public async Task<T> RunInLoadingAsync<T>(Func<Task<T>> action)
    {
        Show();
        try
        {
            return await action();
        }
        finally
        {
            Hide();
        }
    }
}
