using UmlAiGen.ViewModels.Dialogs;

namespace UmlAiGen.Services;

public static class DialogServiceExtensions
{
    extension(AppOverlayDialogService dialogService)
    {
        public Task<IDialogResult> ShowNotificationAsync(
            string title,
            string message,
            List<DialogButton> buttons)
        {
            var parameters = new DialogParameters { { "title", title }, { "message", message }, { "buttons", buttons } };
            return dialogService.ShowAsync<DialogNotificationViewModel>(parameters);
        }

        public Task<IDialogResult> ShowValidationErrorsAsync(
            IReadOnlyList<string> errors)
        {
            var parameters = new DialogParameters
            {
                { "title", "Validation Error" },
                { "errors", errors.ToList() },
                { "buttons", new List<DialogButton> { new("Ok", ButtonResult.OK) } }
            };
            return dialogService.ShowAsync<DialogNotificationViewModel>(parameters);
        }
    }
}
