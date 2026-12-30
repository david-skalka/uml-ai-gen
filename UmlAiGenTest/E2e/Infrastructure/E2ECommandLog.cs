using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace UmlAiGenTest.E2e.Infrastructure;

public sealed class E2ECommandLog : ILoggerProvider
{
    private readonly ConcurrentQueue<string> _messages = new();

    public ILogger CreateLogger(string categoryName) => new Collector(categoryName, _messages);

    public void Dispose()
    {
    }

    public void Clear()
    {
        while (_messages.TryDequeue(out _))
        {
        }
    }

    public bool ContainsCommandExit(string viewModelCommand) =>
        _messages.Any(m => m.Contains("[COMMAND EXIT]", StringComparison.Ordinal)
                           && m.Contains(viewModelCommand, StringComparison.Ordinal));

    private sealed class Collector(string categoryName, ConcurrentQueue<string> messages) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            messages.Enqueue($"{categoryName}: {formatter(state, exception)}");
        }
    }
}
