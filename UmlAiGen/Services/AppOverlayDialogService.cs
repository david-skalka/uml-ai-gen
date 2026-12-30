using ShadUI;
using DialogResult = Prism.Dialogs.DialogResult;

namespace UmlAiGen.Services;

public sealed class AppOverlayDialogService(
    DialogManager dialogManager,
    IContainerExtension container)
{
    public async Task<IDialogResult> ShowAsync<TViewModel>(IDialogParameters parameters)
        where TViewModel : class, IDialogAware
    {
        var dialogAware = container.Resolve<TViewModel>();
        dialogAware.OnDialogOpened(parameters);

        var tcs = new TaskCompletionSource<IDialogResult>();
        var completed = false;

        if (dialogAware is ICloseableDialog closeableDialog)
            closeableDialog.CloseRequested += OnCloseRequested;

        dialogManager
            .CreateDialog(dialogAware)
            .WithCancelCallback(() => Complete(new DialogResult(ButtonResult.Cancel)))
            .WithMaxWidth(920)
            .Show();

        return await tcs.Task;

        void Complete(IDialogResult result)
        {
            if (completed)
                return;
            completed = true;

            if (dialogAware is ICloseableDialog closeable)
                closeable.CloseRequested -= OnCloseRequested;

            var success = result.Result != ButtonResult.Cancel;
            dialogManager.Close(dialogAware, new CloseDialogOptions { Success = success });

            if (dialogAware.CanCloseDialog())
                dialogAware.OnDialogClosed();

            tcs.TrySetResult(result);
        }

        void OnCloseRequested(object? sender, object result) =>
            Complete(result as IDialogResult ?? new DialogResult(ButtonResult.Cancel));
    }
}
