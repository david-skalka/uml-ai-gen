using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using UmlAiGen.Sdk.Automation;

namespace UmlAiGen.Sdk.Test.Automation;

public sealed class NativeComponentAutomationDriver : IComponentAutomationDriver
{
    public Task Click(Control target)
    {
        if (!target.IsVisible || !target.IsEnabled)
            throw new InvalidOperationException($"{target.GetType().Name} is not clickable.");

        var topLevel = TopLevel.GetTopLevel(target)
                       ?? throw new InvalidOperationException($"{target.GetType().Name} has no TopLevel.");

        var localCenter = new Point(target.Bounds.Width / 2, target.Bounds.Height / 2);
        var point = target.TranslatePoint(localCenter, topLevel)
                    ?? throw new InvalidOperationException($"Cannot map {target.GetType().Name} to window.");

        topLevel.MouseMove(point);
        topLevel.MouseDown(point, MouseButton.Left);
        topLevel.MouseUp(point, MouseButton.Left);
        return Task.CompletedTask;
    }

    public Task Fill(TextBox textBox, string text)
    {
        var topLevel = TopLevel.GetTopLevel(textBox)
                       ?? throw new InvalidOperationException("TextBox has no TopLevel.");

        textBox.Focus();
        textBox.Text = "";
        topLevel.KeyTextInput(text);
        return Task.CompletedTask;
    }
}
