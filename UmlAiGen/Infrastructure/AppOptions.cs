using CommandLine;

namespace UmlAiGen.Infrastructure;

public class AppOptions
{
    [Option('u', "url", Required = false, HelpText = "Base URL for the API.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public string ApiUrl { get; init; } = "http://localhost:5000";
}
