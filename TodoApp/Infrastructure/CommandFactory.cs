using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reactive.Concurrency;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using TodoApp.Services;

namespace TodoApp.Infrastructure;

public class CommandFactory(
    ILogger<CommandFactory> logger,
    ErrorHandlerService errorHandler,
    LoadingService loadingService)
{
    // Keeps canExecute subscriptions alive for the app lifetime.
    // ReSharper disable once CollectionNeverQueried.Local
    private readonly CompositeDisposable _subscriptions = new();

    public IRelayCommand Create(Action execute, string viewModelName, string commandName, bool showLoading = true)
    {
        var wrapped = Wrap(execute, viewModelName, commandName, showLoading);
        return new RelayCommand(wrapped);
    }

    public IRelayCommand Create(Action execute, string viewModelName, string commandName,
        IObservable<bool> canExecute, IScheduler outputScheduler, bool showLoading = true)
    {
        var canRun = true;
        var wrapped = Wrap(execute, viewModelName, commandName, showLoading);
        var command = new RelayCommand(wrapped, () => canRun);
        BindCanExecute(canExecute, outputScheduler, value => canRun = value, command.NotifyCanExecuteChanged);
        return command;
    }

    public IRelayCommand<TParam> Create<TParam>(Action<TParam> execute, string viewModelName, string commandName,
        bool showLoading = true)
    {
        var wrapped = Wrap(execute, viewModelName, commandName, showLoading);
        return new RelayCommand<TParam>(parameter => wrapped(parameter!));
    }

    public IAsyncRelayCommand CreateFromTask(Func<Task> execute, string viewModelName, string commandName,
        bool showLoading = true)
    {
        var wrapped = Wrap(execute, viewModelName, commandName, showLoading);
        return new AsyncRelayCommand(wrapped);
    }

    public IAsyncRelayCommand CreateFromTask(Func<Task> execute, string viewModelName, string commandName,
        IObservable<bool> canExecute, IScheduler outputScheduler, bool showLoading = true)
    {
        var canRun = true;
        var wrapped = Wrap(execute, viewModelName, commandName, showLoading);
        var command = new AsyncRelayCommand(wrapped, () => canRun);
        BindCanExecute(canExecute, outputScheduler, value => canRun = value, command.NotifyCanExecuteChanged);
        return command;
    }

    public IAsyncRelayCommand<TParam> CreateFromTask<TParam>(Func<TParam, Task> execute, string viewModelName,
        string commandName, bool showLoading = true)
    {
        var wrapped = Wrap(execute, viewModelName, commandName, showLoading);
        return new AsyncRelayCommand<TParam>(parameter => wrapped(parameter!));
    }

    private void BindCanExecute(
        IObservable<bool> canExecute,
        IScheduler outputScheduler,
        Action<bool> setCanRun,
        Action notifyCanExecuteChanged)
    {
        _subscriptions.Add(canExecute
            .ObserveOn(outputScheduler)
            .Subscribe(value =>
            {
                setCanRun(value);
                notifyCanExecuteChanged();
            }));
    }

    private Action Wrap(Action execute, string viewModelName, string commandName, bool showLoading)
    {
        return () =>
        {
            logger.LogInformation("[COMMAND ENTER] {ViewModelName}.{CommandName}", viewModelName, commandName);
            var stopwatch = Stopwatch.StartNew();
            if (showLoading)
                loadingService.Show();
            try
            {
                execute();
                stopwatch.Stop();
                logger.LogInformation("[COMMAND EXIT] {ViewModelName}.{CommandName} | {Elapsed}ms", viewModelName,
                    commandName, stopwatch.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                LogFault(ex, viewModelName, commandName, stopwatch);
                _ = errorHandler.HandleAsync(ex);
            }
            finally
            {
                if (showLoading)
                    loadingService.Hide();
            }
        };
    }

    private Action<TParam> Wrap<TParam>(Action<TParam> execute, string viewModelName, string commandName,
        bool showLoading)
    {
        return parameter =>
        {
            logger.LogInformation("[COMMAND ENTER] {ViewModelName}.{CommandName} | Param={Param}", viewModelName,
                commandName, FormatParameter(parameter));
            var stopwatch = Stopwatch.StartNew();
            if (showLoading)
                loadingService.Show();
            try
            {
                execute(parameter);
                stopwatch.Stop();
                logger.LogInformation("[COMMAND EXIT] {ViewModelName}.{CommandName} | {Elapsed}ms", viewModelName,
                    commandName, stopwatch.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                LogFault(ex, viewModelName, commandName, stopwatch, parameter);
                _ = errorHandler.HandleAsync(ex);
            }
            finally
            {
                if (showLoading)
                    loadingService.Hide();
            }
        };
    }

    private Func<Task> Wrap(Func<Task> execute, string viewModelName, string commandName, bool showLoading)
    {
        return async () =>
        {
            logger.LogInformation("[COMMAND ENTER] {ViewModelName}.{CommandName}", viewModelName, commandName);
            var stopwatch = Stopwatch.StartNew();
            try
            {
                if (showLoading)
                    await loadingService.RunInLoadingAsync(execute);
                else
                    await execute();
                stopwatch.Stop();
                logger.LogInformation("[COMMAND EXIT] {ViewModelName}.{CommandName} | {Elapsed}ms", viewModelName,
                    commandName, stopwatch.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                LogFault(ex, viewModelName, commandName, stopwatch);
                await errorHandler.HandleAsync(ex);
            }
        };
    }

    private Func<TParam, Task> Wrap<TParam>(Func<TParam, Task> execute, string viewModelName, string commandName,
        bool showLoading)
    {
        return async parameter =>
        {
            logger.LogInformation("[COMMAND ENTER] {ViewModelName}.{CommandName} | Param={Param}", viewModelName,
                commandName, FormatParameter(parameter));
            var stopwatch = Stopwatch.StartNew();
            try
            {
                if (showLoading)
                    await loadingService.RunInLoadingAsync(() => execute(parameter));
                else
                    await execute(parameter);
                stopwatch.Stop();
                logger.LogInformation("[COMMAND EXIT] {ViewModelName}.{CommandName} | {Elapsed}ms", viewModelName,
                    commandName, stopwatch.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                LogFault(ex, viewModelName, commandName, stopwatch, parameter);
                await errorHandler.HandleAsync(ex);
            }
        };
    }

    private void LogFault(Exception ex, string viewModelName, string commandName, Stopwatch sw, object? param = null)
    {
        sw.Stop();
        if (param is not null)
            logger.LogError(ex,
                "[COMMAND FAULT] {ViewModelName}.{CommandName} | Param={Param} | {Elapsed}ms | {Message}",
                viewModelName, commandName, FormatParameter(param), sw.ElapsedMilliseconds, ex.Message);
        else
            logger.LogError(ex, "[COMMAND FAULT] {ViewModelName}.{CommandName} | {Elapsed}ms | {Message}",
                viewModelName, commandName, sw.ElapsedMilliseconds, ex.Message);
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Debug/log formatting only.")]
    private static string FormatParameter<TParam>(TParam parameter)
    {
        return parameter switch
        {
            null => "null",
            string value => value,
            ValueType value => Convert.ToString(value)!,
            _ => JsonConvert.SerializeObject(parameter)
        };
    }
}
