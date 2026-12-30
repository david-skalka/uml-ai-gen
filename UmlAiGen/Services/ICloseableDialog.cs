namespace UmlAiGen.Services;

/// <summary>Dialog view-models raise this to close a ShadUI hosted dialog.</summary>
public interface ICloseableDialog
{
    event EventHandler<object>? CloseRequested;
}
