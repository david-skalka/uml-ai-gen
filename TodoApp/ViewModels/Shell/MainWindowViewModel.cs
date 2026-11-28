using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoApp.Infrastructure;
using TodoApp.Services;
using TodoApp.Views.Login;

namespace TodoApp.ViewModels.Shell;

public partial class MainWindowViewModel : ObservableObject, IDisposable
{
    private readonly IDisposable _authSubscription;
    private readonly IdentityService _identity;
    private readonly AppNavigator _navigator;

    [ObservableProperty] private bool _isAuthenticated;

    [ObservableProperty] private string? _role;

    public MainWindowViewModel(
        AppNavigator navigator,
        IdentityService identity,
        MessageBus messageBus,
        CommandFactory commandFactory)
    {
        _navigator = navigator;
        _identity = identity;
        _authSubscription = messageBus.Listen<AuthChangedMessage>()
            .Subscribe(_ => SyncAuth());

        NavigateCommand = commandFactory.Create<string>(
            _navigator.Navigate,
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

    public IRelayCommand<string> NavigateCommand { get; }

    public IRelayCommand LogoutCommand { get; }

    private void SyncAuth()
    {
        IsAuthenticated = _identity.IsAuthenticated;
        Role = _identity.Role;
    }

    private void Logout()
    {
        _identity.Clear();
        SyncAuth();
        _navigator.Navigate(nameof(LoginPageView));
    }

    public void Dispose() => _authSubscription.Dispose();
}