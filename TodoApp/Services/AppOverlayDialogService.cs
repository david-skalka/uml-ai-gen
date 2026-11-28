using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using TodoApp.UrsaPrism;
using Ursa.Controls;
using DialogResult = Prism.Dialogs.DialogResult;

namespace TodoApp.Services;

public sealed class AppOverlayDialogService(
    IUrsaOverlayDialogService overlayDialogs,
    IContainerExtension container)
{
    public async Task<IDialogResult> ShowAsync<TView, TViewModel>(IDialogParameters parameters)
        where TView : Control
        where TViewModel : class, IDialogAware
    {
        var dialogAware = container.Resolve<TViewModel>();
        dialogAware.OnDialogOpened(parameters);

        var result = await overlayDialogs.ShowCustomAsync<IDialogResult>(
            typeof(TView).Name,
            dialogAware,
            null,
            new OverlayDialogOptions
            {
                CanLightDismiss = false,
                CanDragMove = false,
                IsCloseButtonVisible = false,
                HorizontalAnchor = HorizontalPosition.Center,
                VerticalAnchor = VerticalPosition.Center,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
                TopLevelHashCode = ResolveTopLevel()?.GetHashCode()
            });

        if (dialogAware.CanCloseDialog())
            dialogAware.OnDialogClosed();

        return result ?? new DialogResult(ButtonResult.Cancel);
    }

    private static TopLevel? ResolveTopLevel()
    {
        return Application.Current?.ApplicationLifetime switch
        {
            IClassicDesktopStyleApplicationLifetime desktop => desktop.MainWindow,
            ISingleViewApplicationLifetime single => TopLevel.GetTopLevel(single.MainView),
            _ => (Application.Current as App)?.Shell is { } shell
                ? TopLevel.GetTopLevel(shell)
                : null
        };
    }
}
