namespace UmlAiGenApi.Options;

public class UserSettings
{
    // Bound from configuration; keep init for Options binder.
    // ReSharper disable once AutoPropertyCanBeMadeGetOnly.Global
    public string Salt { get; init; } = "";
}
