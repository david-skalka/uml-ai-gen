using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Logging;
using Prism.DryIoc;
using Refit;
using Serilog;
using ShadUI;
using UmlAiGen.Infrastructure;
using UmlAiGen.Sdk.Controls;
using UmlAiGen.Services;
using UmlAiGen.ViewModels.Alarm;
using UmlAiGen.ViewModels.ChangePassword;
using UmlAiGen.ViewModels.Dialogs;
using UmlAiGen.ViewModels.Gallery;
using UmlAiGen.ViewModels.Home;
using UmlAiGen.ViewModels.Login;
using UmlAiGen.ViewModels.Shell;
using UmlAiGen.ViewModels.TodoList;
using UmlAiGen.ViewModels.Users;
using UmlAiGen.Views.Alarm;
using UmlAiGen.Views.ChangePassword;
using UmlAiGen.Views.Dialogs;
using UmlAiGen.Views.Gallery;
using UmlAiGen.Views.Home;
using UmlAiGen.Views.Login;
using UmlAiGen.Views.Shell;
using UmlAiGen.Views.TodoList;
using UmlAiGen.Views.Users;

namespace UmlAiGen;

public class App : PrismApplication
{
    private readonly AppOptions _appOptions;

    public App(AppOptions appOptions, IApplicationLifetime? applicationLifetime)
    {
        _appOptions = appOptions;
        ApplicationLifetime = applicationLifetime;
    }

    public Control? Shell { get; private set; }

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
                "/tmp/umlaigen-logs/app_.log",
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
        AsyncImageBehavior.Logger = loggerFactory.CreateLogger(typeof(AsyncImageBehavior).FullName!);

        var http = ApiConfig.CreateHttpClient(new BearerTokenHandler(identity)
        {
            InnerHandler = new HttpClientHandler()
        });
        containerRegistry.RegisterInstance(http);
        containerRegistry.RegisterInstance<Func<string, CancellationToken, Task<byte[]>>>(
            http.GetByteArrayAsync);

        var refit = RefitSettings.CamelCase().UseJsonContext(UmlAiGenJsonContext.Default);
        containerRegistry.RegisterSingleton<IUmlAiGenApi>(_ =>
            RestService.ForGenerated<IUmlAiGenApi>(http, refit));

        var dialogManager = new DialogManager()
            .Register<DialogNotificationView, DialogNotificationViewModel>()
            .Register<DialogLoadingView, DialogLoadingViewModel>()
            .Register<DialogTodoListEditView, DialogTodoListEditViewModel>()
            .Register<DialogGroupByNameView, DialogGroupByNameViewModel>()
            .Register<DialogAlarmEditView, DialogAlarmEditViewModel>()
            .Register<DialogUserEditView, DialogUserEditViewModel>();
        containerRegistry.RegisterInstance(dialogManager);

        containerRegistry.RegisterSingleton<AppOverlayDialogService>(c =>
            new AppOverlayDialogService(
                c.Resolve<DialogManager>(),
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
                c.Resolve<IRegionManager>(),
                c.Resolve<IdentityService>(),
                c.Resolve<MessageBus>(),
                c.Resolve<CommandFactory>(),
                c.Resolve<DialogManager>()));

        containerRegistry.RegisterSingleton<LoginPageViewModel>(c =>
            new LoginPageViewModel(
                c.Resolve<IUmlAiGenApi>(),
                c.Resolve<IdentityService>(),
                c.Resolve<MessageBus>(),
                c.Resolve<IRegionManager>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterSingleton<HomePageViewModel>(_ => new HomePageViewModel());

        containerRegistry.RegisterSingleton<GalleryPageViewModel>(c =>
            new GalleryPageViewModel(
                c.Resolve<IUmlAiGenApi>(),
                c.Resolve<Func<string, CancellationToken, Task<byte[]>>>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterSingleton<TodoListPageViewModel>(c =>
            new TodoListPageViewModel(
                c.Resolve<IUmlAiGenApi>(),
                c.Resolve<AppOverlayDialogService>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterSingleton<AlarmPageViewModel>(c =>
            new AlarmPageViewModel(
                c.Resolve<IUmlAiGenApi>(),
                c.Resolve<AppOverlayDialogService>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterSingleton<UsersPageViewModel>(c =>
            new UsersPageViewModel(
                c.Resolve<IUmlAiGenApi>(),
                c.Resolve<AppOverlayDialogService>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterSingleton<ChangePasswordPageViewModel>(c =>
            new ChangePasswordPageViewModel(
                c.Resolve<IUmlAiGenApi>(),
                c.Resolve<AppOverlayDialogService>(),
                c.Resolve<LoadingService>(),
                c.Resolve<CommandFactory>()));

        containerRegistry.RegisterForNavigation<LoginPageView, LoginPageViewModel>();
        containerRegistry.RegisterForNavigation<HomePageView, HomePageViewModel>();
        containerRegistry.RegisterForNavigation<GalleryPageView, GalleryPageViewModel>();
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
                c.Resolve<IUmlAiGenApi>(),
                c.Resolve<CommandFactory>()));
        containerRegistry.Register<DialogGroupByNameViewModel>(c =>
            new DialogGroupByNameViewModel(
                c.Resolve<IUmlAiGenApi>(),
                c.Resolve<CommandFactory>()));
        containerRegistry.Register<DialogAlarmEditViewModel>(c =>
            new DialogAlarmEditViewModel(
                c.Resolve<IUmlAiGenApi>(),
                c.Resolve<CommandFactory>()));
        containerRegistry.Register<DialogUserEditViewModel>(c =>
            new DialogUserEditViewModel(
                c.Resolve<IUmlAiGenApi>(),
                c.Resolve<CommandFactory>()));
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        Container.Resolve<IRegionManager>()
            .RequestNavigate(RegionNames.ContentRegion, nameof(LoginPageView));
    }
}
