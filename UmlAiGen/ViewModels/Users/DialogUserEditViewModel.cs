using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UmlAiGen.Infrastructure;
using UmlAiGen.Services;
using Refit;

namespace UmlAiGen.ViewModels.Users;

public sealed partial class DialogUserEditViewModel : DialogViewModelBase
{
    private readonly IUmlAiGenApi _api;

    private int _id;

    [ObservableProperty] public partial string LoginName { get; set; } = string.Empty;

    [ObservableProperty] public partial string Password { get; set; } = string.Empty;

    [ObservableProperty] public partial string Role { get; set; } = AppRoles.User;

    [ObservableProperty] public partial IReadOnlyList<string> ValidationErrors { get; set; } = [];

    public DialogUserEditViewModel(
        IUmlAiGenApi api,
        CommandFactory commandFactory)
    {
        _api = api;
        SaveCommand = commandFactory.CreateFromTask(SaveAsync, nameof(DialogUserEditViewModel),
            nameof(SaveCommand));
        CancelCommand = commandFactory.Create(Cancel, nameof(DialogUserEditViewModel),
            nameof(CancelCommand), false);
    }

    public IReadOnlyList<string> Roles { get; } = [AppRoles.User, AppRoles.Admin];

    public IAsyncRelayCommand SaveCommand { get; }

    public IRelayCommand CancelCommand { get; }

    public override void OnDialogOpened(IDialogParameters parameters)
    {
        var item = parameters.GetValue<UserDto>("item");
        _id = item.Id;
        LoginName = item.Login;
        Role = item.Role == "" ? AppRoles.User : item.Role;
        Password = string.Empty;
        ValidationErrors = [];
    }

    private async Task SaveAsync()
    {
        ValidationErrors = [];

        try
        {
            var result = new DialogResult(ButtonResult.OK);
            var trimmedLogin = LoginName.Trim();

            if (_id == 0)
            {
                var created = await _api.UsersCreateAsync(new UserDto
                {
                    Login = trimmedLogin,
                    Password = Password,
                    Role = Role
                });
                result.Parameters.Add("item", created);
            }
            else
            {
                var updated = await _api.UsersUpdateAsync(new UserDto
                {
                    Id = _id,
                    Login = trimmedLogin,
                    Password = Password,
                    Role = Role
                });
                result.Parameters.Add("item", updated);
            }

            CloseDialog(result);
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            ValidationErrors = ex.Get400Error();
        }
    }

    private void Cancel()
    {
        CloseDialog(new DialogResult(ButtonResult.Cancel));
    }
}