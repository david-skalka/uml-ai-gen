using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UmlAiGen.Infrastructure;
using UmlAiGen.Services;
using UmlAiGen.Views.Home;
using Refit;

namespace UmlAiGen.ViewModels.Login;

public partial class LoginPageViewModel : ObservableObject
{
    private readonly IUmlAiGenApi _api;
    private readonly IdentityService _identity;
    private readonly MessageBus _messageBus;
    private readonly IRegionManager _regionManager;

    [ObservableProperty] public partial string LoginName { get; set; } = "";

    [ObservableProperty] public partial string Password { get; set; } = "";

    [ObservableProperty] public partial IReadOnlyList<string> ValidationErrors { get; set; } = [];

    public LoginPageViewModel(
        IUmlAiGenApi api,
        IdentityService identity,
        MessageBus messageBus,
        IRegionManager regionManager,
        CommandFactory commandFactory)
    {
        _api = api;
        _identity = identity;
        _messageBus = messageBus;
        _regionManager = regionManager;

        LoginCommand = commandFactory.CreateFromTask(
            LoginAsync,
            nameof(LoginPageViewModel),
            nameof(LoginCommand));
    }

    public IAsyncRelayCommand LoginCommand { get; }

    private async Task LoginAsync()
    {
        ValidationErrors = [];

        try
        {
            var response = await _api.LoginAsync(new LoginRequestDto
            {
                Login = LoginName,
                Password = Password
            });
            _identity.Set(response.Token, response.Login, response.Role);
            _messageBus.SendMessage(new AuthChangedMessage());
            Password = "";
            _regionManager.RequestNavigate(RegionNames.ContentRegion, nameof(HomePageView));
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            ValidationErrors = ["Invalid credentials"];
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            ValidationErrors = ex.Get400Error();
        }
    }
}
