using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShadUI;
using UmlAiGen.Infrastructure;
using UmlAiGen.Services;
using UmlAiGen.Views.Login;

namespace UmlAiGen.ViewModels.Shell;

public partial class MainWindowViewModel : ObservableObject, IDisposable
{
    private readonly IDisposable _authSubscription;
    private readonly IdentityService _identity;
    private readonly IRegionManager _regionManager;

    [ObservableProperty] public partial bool IsAuthenticated { get; set; }

    [ObservableProperty] public partial string? Role { get; set; }

    public MainWindowViewModel(
        IRegionManager regionManager,
        IdentityService identity,
        MessageBus messageBus,
        CommandFactory commandFactory,
        DialogManager dialogManager)
    {
        _regionManager = regionManager;
        _identity = identity;
        DialogManager = dialogManager;
        _authSubscription = messageBus.Listen<AuthChangedMessage>()
            .Subscribe(_ => SyncAuth());

        NavigateCommand = commandFactory.Create<string>(
            Navigate,
            nameof(MainWindowViewModel),
            nameof(NavigateCommand),
            false);

        LogoutCommand = commandFactory.Create(
            Logout,
            nameof(MainWindowViewModel),
            nameof(LogoutCommand),
            false);

        SyncAuth();
    }

    public DialogManager DialogManager { get; }

    public IRelayCommand<string> NavigateCommand { get; }

    public IRelayCommand LogoutCommand { get; }

    private void Navigate(string viewName) =>
        _regionManager.RequestNavigate(RegionNames.ContentRegion, viewName);

    private void SyncAuth()
    {
        IsAuthenticated = _identity.IsAuthenticated;
        Role = _identity.Role;
    }

    private void Logout()
    {
        _identity.Clear();
        SyncAuth();
        Navigate(nameof(LoginPageView));
    }

    public void Dispose()
    {
        _authSubscription.Dispose();
        GC.SuppressFinalize(this);
    }
}
