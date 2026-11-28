using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Logging;
using Prism.DryIoc;
using Refit;
using Serilog;
using TodoApp.Infrastructure;
using TodoApp.Services;
using TodoApp.ViewModels.Alarm;
using TodoApp.ViewModels.ChangePassword;
using TodoApp.ViewModels.Dialogs;
using TodoApp.ViewModels.Home;
using TodoApp.ViewModels.Login;
using TodoApp.ViewModels.Shell;
using TodoApp.ViewModels.TodoList;
using TodoApp.ViewModels.Users;
using TodoApp.Views.Alarm;
using TodoApp.Views.ChangePassword;
using TodoApp.Views.Dialogs;
using TodoApp.Views.Home;
using TodoApp.Views.Login;
using TodoApp.Views.Shell;
using TodoApp.Views.TodoList;
using TodoApp.Views.Users;
using TodoApp.UrsaPrism;

namespace TodoApp;

public class App : PrismApplication
{
    private readonly AppOptions _appOptions;

    public App(AppOptions appOptions, IApplicationLifetime? applicationLifetime)
    {
        _appOptions = appOptions;
        ApplicationLifetime = applicationLifetime;
    }

    public Control? Shell { get; protected set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        base.Initialize();
    }

    protected override AvaloniaObject CreateShell()
    {
        var window = Container.Resolve<MainWindow>();
        window.DataContext = Container.Resolve<MainWindowViewModel>();
        Shell = window;
        return window;
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterInstance(_appOptions);
        ApiConfig.BaseAddress = new Uri(_appOptions.ApiUrl.TrimEnd('/') + "/");

        containerRegistry.RegisterInstance(new MessageBus());

        var identity = new IdentityService();
        containerRegistry.RegisterInstance(identity);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()
            .WriteTo.Console(
                outputTemplate:
                "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                "/tmp/todoapp-logs/app_.log",
                rollingInterval: RollingInterval.Day,
                rollOnFileSizeLimit: true,
                fileSizeLimitBytes: 10 * 1024 * 1024,
                retainedFileCountLimit: 10,
                shared: true,
                flushToDiskInterval: TimeSpan.FromSeconds(1))
            .WriteTo.Sink(
                new ApiLogSink(_appOptions.ApiUrl, () => identity.Token, 250),
                restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Debug)
            .CreateLogger();
        ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder.AddSerilog());
        containerRegistry.RegisterInstance(loggerFactory);
        containerRegistry.Register(typeof(ILogger<>), typeof(Logger<>));

        var http = ApiConfig.CreateHttpClient(new BearerTokenHandler(identity)
        {
            InnerHandler = new HttpClientHandler()
        });
        containerRegistry.RegisterInstance(http);

        var refit = RefitSettings.CamelCase().UseJsonContext(TodoAppJsonContext.Default);
        containerRegistry.RegisterSingleton<ITodoAppApi>(_ =>
            RestService.ForGenerated<ITodoAppApi>(http, refit));

        containerRegistry.RegisterSingleton<AppNavigator>(c =>
            new AppNavigator(
                c.Resolve<IRegionManager>(),
                c.Resolve<IdentityService>()));

        containerRegistry.RegisterUrsaDialogService();
        containerRegistry.RegisterUrsaDialogView<DialogNotificationView>(nameof(DialogNotificationView));
        containerRegistry.RegisterUrsaDialogView<DialogLoadingView>(nameof(DialogLoadingView));
        containerRegistry.RegisterUrsaDialogView<DialogTodoListEditView>(nameof(DialogTodoListEditView));
        containerRegistry.RegisterUrsaDialogView<DialogGroupByNameView>(nameof(DialogGroupByNameView));
        containerRegistry.RegisterUrsaDialogView<DialogAlarmEditView>(nameof(DialogAlarmEditView));
        containerRegistry.RegisterUrsaDialogView<DialogUserEditView>(nameof(DialogUserEditView));

        containerRegistry.RegisterSingleton<AppOverlayDialogService>(c =>
            new AppOverlayDialogService(
                c.Resolve<IUrsaOverlayDialogService>(),
                c.Resolve<IContainerExtension>()));

        containerRegistry.RegisterSingleton<ErrorHandlerService>(c =>
            new ErrorHandlerService(
                c.Resolve<AppOverlayDialogService>(),
                c.Resolve<ILogger<ErrorHandlerService>>()));

        containerRegistry.RegisterSingleton<LoadingService>(c =>
            new LoadingService(
                c.Resolve<AppOverlayDialogService>(),
                c.Resolve<MessageBus>()));

        containerRegistry.RegisterSingleton<CommandFactory>(c =>
            new CommandFactory(
                c.Resolve<ILogger<CommandFactory>>(),
                c.Resolve<ErrorHandlerService>(),
                c.Resolve<LoadingService>()));

        containerRegistry.RegisterSingleton<MainWindowViewModel>(c =>
            new MainWindowViewModel(
                c.Resolve<AppNavigator>(),
                c.Resolve<IdentityService>(),
                c.Resolve<MessageBus>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterSingleton<LoginPageViewModel>(c =>
            new LoginPageViewModel(
                c.Resolve<ITodoAppApi>(),
                c.Resolve<IdentityService>(),
                c.Resolve<MessageBus>(),
                c.Resolve<AppNavigator>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterSingleton<HomePageViewModel>(_ => new HomePageViewModel());

        containerRegistry.RegisterSingleton<TodoListPageViewModel>(c =>
            new TodoListPageViewModel(
                c.Resolve<ITodoAppApi>(),
                c.Resolve<AppOverlayDialogService>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterSingleton<AlarmPageViewModel>(c =>
            new AlarmPageViewModel(
                c.Resolve<ITodoAppApi>(),
                c.Resolve<AppOverlayDialogService>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterSingleton<UsersPageViewModel>(c =>
            new UsersPageViewModel(
                c.Resolve<ITodoAppApi>(),
                c.Resolve<AppOverlayDialogService>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterSingleton<ChangePasswordPageViewModel>(c =>
            new ChangePasswordPageViewModel(
                c.Resolve<ITodoAppApi>(),
                c.Resolve<AppOverlayDialogService>(),
                c.Resolve<LoadingService>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterForNavigation<LoginPageView, LoginPageViewModel>();
        containerRegistry.RegisterForNavigation<HomePageView, HomePageViewModel>();
        containerRegistry.RegisterForNavigation<TodoListPageView, TodoListPageViewModel>();
        containerRegistry.RegisterForNavigation<AlarmPageView, AlarmPageViewModel>();
        containerRegistry.RegisterForNavigation<UsersPageView, UsersPageViewModel>();
        containerRegistry.RegisterForNavigation<ChangePasswordPageView, ChangePasswordPageViewModel>();

        containerRegistry.Register<MainWindow>();

        containerRegistry.Register<DialogNotificationViewModel>(c =>
            new DialogNotificationViewModel(c.Resolve<CommandFactory>()));
        containerRegistry.Register<DialogLoadingViewModel>(c =>
            new DialogLoadingViewModel(c.Resolve<MessageBus>()));
        containerRegistry.Register<DialogTodoListEditViewModel>(c =>
            new DialogTodoListEditViewModel(
                c.Resolve<ITodoAppApi>(),
                c.Resolve<CommandFactory>()));
        containerRegistry.Register<DialogGroupByNameViewModel>(c =>
            new DialogGroupByNameViewModel(
                c.Resolve<ITodoAppApi>(),
                c.Resolve<CommandFactory>()));
        containerRegistry.Register<DialogAlarmEditViewModel>(c =>
            new DialogAlarmEditViewModel(
                c.Resolve<ITodoAppApi>(),
                c.Resolve<CommandFactory>()));
        containerRegistry.Register<DialogUserEditViewModel>(c =>
            new DialogUserEditViewModel(
                c.Resolve<ITodoAppApi>(),
                c.Resolve<CommandFactory>()));
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        Container.Resolve<IRegionManager>()
            .RequestNavigate(RegionNames.ContentRegion, nameof(LoginPageView));
    }
}
