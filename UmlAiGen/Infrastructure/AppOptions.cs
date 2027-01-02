using CommandLine;
using JetBrains.Annotations;

namespace UmlAiGen.Infrastructure;

public class AppOptions
{
    [Option('u', "url", Required = false, HelpText = "Base URL for the API.")]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    public string ApiUrl { get; init; } = "http://localhost:5000";

    [Option('a', "automation-url", Required = false, HelpText = "URL of the automation HTTP server.")]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    public string AutomationUrl { get; init; } = "http://127.0.0.1:5123";
}
