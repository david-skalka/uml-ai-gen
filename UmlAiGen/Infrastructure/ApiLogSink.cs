using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Serilog.Core;
using Serilog.Events;

namespace UmlAiGen.Infrastructure;

public class ApiLogSink(string baseUrl, Func<string?> getToken, int maxErrorObjectLength) : ILogEventSink
{
    private readonly HttpClient _httpClient = new();

    private static readonly Dictionary<LogEventLevel, string> LevelMap = new()
    {
        { LogEventLevel.Debug, "debug" },
        { LogEventLevel.Error, "error" },
        { LogEventLevel.Fatal, "error" },
        { LogEventLevel.Information, "info" },
        { LogEventLevel.Verbose, "debug" },
        { LogEventLevel.Warning, "warn" }
    };

    public async void Emit(LogEvent logEvent)
    {
        try
        {
            await EmitCoreAsync(logEvent);
        }
        catch (HttpRequestException ex)
        {
            Serilog.Debugging.SelfLog.WriteLine("ApiLogSink: Failed to send log to API: {0}", ex.Message);
        }
        catch (TaskCanceledException ex) when (!ex.CancellationToken.IsCancellationRequested)
        {
            Serilog.Debugging.SelfLog.WriteLine("ApiLogSink: Log request timed out: {0}", ex.Message);
        }
        catch (Exception ex)
        {
            Serilog.Debugging.SelfLog.WriteLine("ApiLogSink: Unexpected error sending log: {0}", ex.Message);
        }
    }

    private async Task EmitCoreAsync(LogEvent logEvent)
    {
        var token = getToken();
        if (string.IsNullOrEmpty(token))
            return;

        var exceptionText = logEvent.Exception?.ToString();
        var logEntry = new
        {
            level = LevelMap[logEvent.Level],
            name = logEvent.Properties.TryGetValue("SourceContext", out var property)
                ? property.ToString().Trim('"')
                : "ClientApp",
            message = logEvent.RenderMessage(),
            errorObject = exceptionText?[..Math.Min(exceptionText.Length, maxErrorObjectLength)]
        };

        var json = JsonSerializer.Serialize(logEntry);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl.TrimEnd('/')}/api/client-logs/my");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Content = content;

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}
