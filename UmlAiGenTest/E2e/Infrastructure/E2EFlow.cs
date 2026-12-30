using System.Diagnostics;
using System.Linq.Expressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using UmlAiGen;
using UmlAiGen.Services;
using UmlAiGenApi;
using UmlAiGenTest.Integration.Infrastructure;
using UmlAiGenTest.Integration.Seeders;

namespace UmlAiGenTest.E2e.Infrastructure;

public sealed class E2EFlow : IAsyncDisposable
{
    private readonly CustomWebApplicationFactory<Program> _factory = new();
    private readonly CancellationTokenSource _cts = new();
    private HeadlessUnitTestSession? _session;
    private E2ECommandLog? _commandLog;
    private string? _seederAqName;
    private (string Login, string Role)? _identity;

    public static E2EFlow New()
    {
        var e = new E2EFlow();
        E2EApp.ApiFactory = e._factory;
        return e;
    }

    public E2EFlow Seeder<TSeeder>() where TSeeder : ISeeder, new()
    {
        _seederAqName = typeof(TSeeder).AssemblyQualifiedName;
        var seeder = new TSeeder();
        var db = _factory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>();
        seeder.Clear(db);
        seeder.Seed(db);
        return this;
    }

    public E2EFlow MockApiUser(string login, string role)
    {
        _factory.Services.GetRequiredService<TestAuthHandlerUserProvider>().SetUser(login, [role]);
        return this;
    }

    public E2EFlow Identity(string login, string role)
    {
        _identity = (login, role);
        return this;
    }

    public E2EFlow BeginSession()
    {
        if (_session is not null)
            throw new InvalidOperationException("Session already started.");

        E2EApp.ApiFactory = _factory;
        _session = HeadlessUnitTestSession.StartNew(typeof(E2EAppBuilder));
        return this;
    }

    public Task Run<TPage, TVm>(Func<Host<TPage, TVm>, Task> body)
        where TPage : Control
        where TVm : class =>
        RunCore(waitFor: null, body);

    public Task Run<TPage, TVm>(
        Expression<Func<TVm, object>> waitFor,
        Func<Host<TPage, TVm>, Task> body)
        where TPage : Control
        where TVm : class =>
        RunCore(waitFor, body);

    private Task<bool> RunCore<TPage, TVm>(
        Expression<Func<TVm, object>>? waitFor,
        Func<Host<TPage, TVm>, Task> body)
        where TPage : Control
        where TVm : class
    {
        var session = Session;
        return session.Dispatch(async () =>
        {
            var page = await OpenPage<TPage, TVm>();
            if (waitFor is not null)
                await WaitForCommand(waitFor);
            await body(page);
            return true;
        }, _cts.Token);
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822:Mark members as static")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBeMadeStatic.Global")]
    public async Task UseDialog<TDialog, TVm>(Func<Host<TDialog, TVm>, Task> body)
        where TDialog : Control
        where TVm : class
    {
        var control = await AvaloniaUiExtensions.WaitForComponentAsync<TDialog>();
        await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Loaded);
        await body(new Host<TDialog, TVm>(control));
    }

    public Task ClearCommandLog()
    {
        CommandLog.Clear();
        return Task.CompletedTask;
    }

    public async Task WaitForCommand<TViewModel>(
        Expression<Func<TViewModel, object>> command,
        int timeoutMs = 10000)
    {
        var key = $"{typeof(TViewModel).Name}.{ExpressionMemberName(command.Body)}";
        var start = Environment.TickCount64;
        while (!CommandLog.ContainsCommandExit(key))
        {
            if (Environment.TickCount64 - start > timeoutMs)
                throw new TimeoutException($"Timed out waiting for [COMMAND EXIT] {key}.");

            await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
            await Task.Delay(50);
        }
    }

    private static string ExpressionMemberName(Expression body) =>
        body switch
        {
            MemberExpression member => member.Member.Name,
            UnaryExpression { Operand: MemberExpression member } => member.Member.Name,
            _ => throw new ArgumentException($"Unsupported expression: {body}")
        };

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822:Mark members as static")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBeMadeStatic.Global")]
    public Task Find<T>(Func<T, bool>? match = null) where T : Visual =>
        AvaloniaUiExtensions.WaitForComponentAsync(match);

    public ValueTask DisposeAsync()
    {
        _cts.Cancel();
        try
        {
            _session?.Dispose();
        }
        catch (Exception ex)
        {
            Trace.WriteLine(ex);
        }

        _session = null;
        _commandLog = null;

        try
        {
            _factory.Services.GetRequiredService<TestAuthHandlerUserProvider>().SetUser("", []);
            if (_seederAqName is not null)
            {
                var seeder = (ISeeder)Activator.CreateInstance(Type.GetType(_seederAqName)!)!;
                seeder.Clear(
                    _factory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>());
            }
        }
        catch (Exception ex)
        {
            Trace.WriteLine(ex);
        }

        E2EApp.Reset();
        try
        {
            _factory.Dispose();
        }
        catch (Exception ex)
        {
            Trace.WriteLine(ex);
        }

        _cts.Dispose();
        return ValueTask.CompletedTask;
    }

    public sealed class Host<TView, TVm>(TView control)
        where TView : Control
        where TVm : class
    {
        private TView Control { get; } = control;

        public Task Fill(Expression<Func<TVm, object?>> bound, string text)
        {
            FindBound<TextBox>(TextBox.TextProperty, bound).TypeText(text);
            return Task.CompletedTask;
        }

        public Task Select(Expression<Func<TVm, object?>> bound, object? value)
        {
            FindBound<ComboBox>(SelectingItemsControl.SelectedItemProperty, bound).SelectedItem = value;
            return Task.CompletedTask;
        }

        public Task Click(Expression<Func<TVm, object?>> bound)
        {
            var name = MemberName(bound.Body);
            Control.FindComponent<Button>(b => b.IsBoundTo(Button.CommandProperty, name)).MouseClick();
            return Task.CompletedTask;
        }

        public Task Click<TControl>(Func<TControl, bool> match)
            where TControl : Control
        {
            Control.FindComponent(match).MouseClick();
            return Task.CompletedTask;
        }

        public Task SelectRow<TItem>(Expression<Func<TVm, object?>> items, Func<TItem, bool> match)
        {
            var grid = FindBound<DataGrid>(DataGrid.ItemsSourceProperty, items);
            grid.SelectedItem = ItemsSync<TItem>(items).Single(match);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<TItem>> Items<TItem>(Expression<Func<TVm, object?>> items) =>
            Task.FromResult(ItemsSync<TItem>(items));

        private IReadOnlyList<TItem> ItemsSync<TItem>(Expression<Func<TVm, object?>> items)
        {
            return Control.BoundItems<TItem>(MemberName(items.Body));
        }

        private TControl FindBound<TControl>(AvaloniaProperty property, Expression<Func<TVm, object?>> bound)
            where TControl : Control
        {
            return Control.FindComponent<TControl>(c => c.IsBoundTo(property, MemberName(bound.Body)));
        }

        private static string MemberName(Expression body) =>
            body switch
            {
                _ => ExpressionMemberName(body)
            };
    }

    private async Task<Host<TPage, TVm>> OpenPage<TPage, TVm>()
        where TPage : Control
        where TVm : class
    {
        var app = (E2EApp)Application.Current!;
        _commandLog = app.Container.Resolve<E2ECommandLog>();

        if (app.Shell is Window shellWindow)
        {
            shellWindow.Width = 1024;
            shellWindow.Height = 768;
            shellWindow.Show();
        }
        else
        {
            new Window { Width = 1024, Height = 768, Content = app.Shell }.Show();
        }

        if (_identity is { } id)
            app.Container.Resolve<IdentityService>().Set("e2e-token", id.Login, id.Role);

        app.Container.Resolve<IRegionManager>()
            .RequestNavigate(RegionNames.ContentRegion, typeof(TPage).Name);

        var page = await AvaloniaUiExtensions.WaitForComponentAsync<TPage>();
        await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Loaded);
        return new Host<TPage, TVm>(page);
    }

    private E2ECommandLog CommandLog =>
        _commandLog ?? throw new InvalidOperationException("Command log is available only inside Run.");

    private HeadlessUnitTestSession Session =>
        _session ?? throw new InvalidOperationException("Call BeginSession() from [SetUp] first.");
}
