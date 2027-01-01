using Avalonia.Controls;

namespace UmlAiGen.Sdk.Automation;

public interface IComponentAutomationDriver
{
    Task Click(Control target);

    Task Fill(TextBox textBox, string text);
}
