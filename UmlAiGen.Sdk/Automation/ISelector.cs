using Avalonia;
using Avalonia.Controls;

namespace UmlAiGen.Sdk.Automation;

public interface ISelector
{
    AvaloniaProperty Property { get; }

    Control Find(Visual root);
}
