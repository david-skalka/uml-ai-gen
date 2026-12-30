using CommunityToolkit.Mvvm.ComponentModel;
using TodoApp.Services;

namespace TodoApp.ViewModels;

public abstract class DialogViewModelBase : ObservableObject, IDialogAware, ICloseableDialog
{
    public event EventHandler<object>? CloseRequested;

    public DialogCloseListener RequestClose => default!;

    public virtual bool CanCloseDialog() => true;

    public virtual void OnDialogClosed()
    {
    }

    public abstract void OnDialogOpened(IDialogParameters parameters);

    protected void Close() => CloseDialog(new DialogResult(ButtonResult.Cancel));

    protected void CloseDialog(IDialogResult result) => CloseRequested?.Invoke(this, result);
}
