using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;
using Refit;
using UmlAiGen.ViewModels.Dialogs;

namespace UmlAiGen.Services;

[ExcludeFromCodeCoverage]
public class ErrorHandlerService(AppOverlayDialogService dialogService, ILogger<ErrorHandlerService> logger)
{
    public async Task HandleAsync(Exception ex)
    {
        if (ex is ApiException { StatusCode: System.Net.HttpStatusCode.BadRequest } apiException)
        {
            logger.LogWarning("Validation error: {Response}", apiException.Content);
            await dialogService.ShowValidationErrorsAsync(apiException.Get400Error());
            return;
        }

        logger.LogError(ex, "Unhandled error");

        var buttons = new List<DialogButton> { new("Ok", ButtonResult.OK), new("Exit", ButtonResult.Abort) };
        var result = await dialogService.ShowNotificationAsync(ex.GetType().Name, ex.ToString(), buttons);

        if (result.Result == ButtonResult.Abort)
            Environment.Exit(0);
    }
}
