using CommunityToolkit.Mvvm.ComponentModel;
using UmlAiGen.Services;

namespace UmlAiGen.ViewModels;

public abstract class DialogViewModelBase : ObservableObject, IDialogAware, ICloseableDialog
{
    public event EventHandler<object>? CloseRequested;

    public DialogCloseListener RequestClose => default!;

    public virtual bool CanCloseDialog() => true;

    public virtual void OnDialogClosed()
    {
    }

    public abstract void OnDialogOpened(IDialogParameters parameters);

    protected void CloseDialog(IDialogResult result) => CloseRequested?.Invoke(this, result);
}
