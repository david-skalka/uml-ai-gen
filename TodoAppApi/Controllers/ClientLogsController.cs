using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TodoAppApi.Controllers;

[ApiController]
[Authorize]
[Route("api/client-logs")]
public class ClientLogsController(ILogger<ClientLogsController> logger) : ControllerBase
{
    [HttpPost("my")]
    public IActionResult Post([FromBody] ClientLogEntry entry)
    {
        logger.Log(
            MapLevel(entry.Level),
            "ClientLog [{Name}] {Message}{ErrorObject}",
            entry.Name,
            entry.Message,
            string.IsNullOrEmpty(entry.ErrorObject) ? "" : $" | {entry.ErrorObject}");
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
    [Required] public string Level { get; set; } = "info";

    [Required] public string Name { get; set; } = "ClientApp";

    [Required] public string Message { get; set; } = "";

    // Set by JSON deserialization from the client ApiLogSink.
    // ReSharper disable once UnusedAutoPropertyAccessor.Global
    public string? ErrorObject { get; init; }
}
