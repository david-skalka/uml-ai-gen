using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace UmlAiGen.Sdk.Automation;

public sealed class AutomationLoggerProvider : ILoggerProvider
{
    public ConcurrentQueue<string> Messages { get; } = new();

    public ILogger CreateLogger(string categoryName) => new Collector(categoryName, Messages);

    public void Clear()
    {
        while (Messages.TryDequeue(out _))
        {
        }
    }

    public void Dispose()
    {
    }

    private sealed class Collector(string categoryName, ConcurrentQueue<string> messages) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            messages.Enqueue($"{categoryName}: {formatter(state, exception)}");
        }
    }
}
