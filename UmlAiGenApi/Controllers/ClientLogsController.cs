using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UmlAiGenApi.Controllers;

[ApiController]
[Authorize]
[Route("api/client-logs")]
public class ClientLogsController(ILogger<ClientLogsController> logger) : ControllerBase
{
    [HttpPost("my")]
    public IActionResult Post([FromBody] ClientLogEntry entry)
    {
        var level = MapLevel(entry.Level);
        if (logger.IsEnabled(level))
        {
            logger.Log(
                level,
                "ClientLog [{Name}] {Message}{ErrorObject}",
                entry.Name,
                entry.Message,
                string.IsNullOrEmpty(entry.ErrorObject) ? "" : $" | {entry.ErrorObject}");
        }

        return Ok();
    }

    private static LogLevel MapLevel(string level) => level switch
    {
        "debug" => LogLevel.Debug,
        "info" => LogLevel.Information,
        "warn" => LogLevel.Warning,
        "error" => LogLevel.Error,
        _ => LogLevel.Information
    };
}

public class ClientLogEntry
{
    // ReSharper disable AutoPropertyCanBeMadeGetOnly.Global
    [Required] public string Level { get; set; } = "info";

    [Required] public string Name { get; set; } = "ClientApp";

    [Required] public string Message { get; set; } = "";

    // ReSharper disable once UnusedAutoPropertyAccessor.Global — JSON from ApiLogSink
    public string? ErrorObject { get; set; }
    // ReSharper restore AutoPropertyCanBeMadeGetOnly.Global
}
