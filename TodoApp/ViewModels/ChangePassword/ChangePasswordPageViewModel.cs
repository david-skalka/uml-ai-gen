using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoApp.Infrastructure;
using TodoApp.Services;
using TodoApp.ViewModels.Dialogs;
using Refit;

namespace TodoApp.ViewModels.ChangePassword;

public partial class ChangePasswordPageViewModel : ObservableObject
{
    private readonly ITodoAppApi _api;
    private readonly AppOverlayDialogService _dialogService;
    private readonly LoadingService _loadingService;

    [ObservableProperty] private string _confirmNewPassword = "";

    [ObservableProperty] private string _newPassword = "";

    [ObservableProperty] private string _oldPassword = "";

    [ObservableProperty] private IReadOnlyList<string> _validationErrors = [];

    public ChangePasswordPageViewModel(
        ITodoAppApi api,
        AppOverlayDialogService dialogService,
        LoadingService loadingService,
        CommandFactory commandFactory)
    {
        _api = api;
        _dialogService = dialogService;
        _loadingService = loadingService;
        ChangePasswordCommand = commandFactory.CreateFromTask(
            ChangePasswordAsync,
            nameof(ChangePasswordPageViewModel),
            nameof(ChangePasswordCommand),
            false);
    }

    public IAsyncRelayCommand ChangePasswordCommand { get; }

    private async Task ChangePasswordAsync()
    {
        ValidationErrors = [];

        try
        {
            await _loadingService.RunInLoadingAsync(() =>
                _api.ChangePasswordAsync(new ChangePasswordRequestDto
                {
                    OldPassword = OldPassword,
                    NewPassword = NewPassword,
                    ConfirmNewPassword = ConfirmNewPassword
                }));

            OldPassword = "";
            NewPassword = "";
            ConfirmNewPassword = "";

            await _dialogService.ShowNotificationAsync(
                "Change Password",
                "Password changed",
                [new DialogButton("Ok", ButtonResult.OK)]);
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            ValidationErrors = ex.Get400Error();
        }
    }
}