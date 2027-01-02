using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Threading;
using Avalonia.VisualTree;
using static UmlAiGen.Sdk.Extensions.ObservableExtensions;

namespace UmlAiGen.Sdk.Automation;

public sealed class RealInstanceComponentAutomationDriver : IComponentAutomationDriver
{
    private readonly IInputDevice _mouseDevice = (IInputDevice)typeof(MouseDevice)
        .GetProperty("Primary", BindingFlags.Static | BindingFlags.NonPublic)!
        .GetValue(null)!;

    private static readonly ConstructorInfo PointerConstructor = typeof(RawPointerEventArgs)
        .GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
        .Single(c => c.GetParameters().Length == 6
                     && c.GetParameters()[3].ParameterType == typeof(RawPointerEventType)
                     && c.GetParameters()[4].ParameterType == typeof(Point));

    public async Task Click(Control target)
    {
        if (!target.IsVisible || !target.IsEnabled)
            throw new InvalidOperationException($"{target.GetType().Name} is not clickable.");

        var topLevel = TopLevel.GetTopLevel(target)
                       ?? throw new InvalidOperationException($"{target.GetType().Name} has no TopLevel.");

        var localCenter = new Point(target.Bounds.Width / 2, target.Bounds.Height / 2);
        var point = target.TranslatePoint(localCenter, topLevel)
                    ?? throw new InvalidOperationException($"Cannot map {target.GetType().Name} to window.");

        await WaitUntilAsync(
            async _ => await Dispatcher.UIThread.InvokeAsync(() => HitTestTarget(topLevel, target, point)),
            2000,
            msg: $"{target.GetType().Name} is covered by another element.");

        SendPointer(topLevel, RawPointerEventType.Move, point, RawInputModifiers.None);
        SendPointer(topLevel, RawPointerEventType.LeftButtonDown, point, RawInputModifiers.LeftMouseButton);
        SendPointer(topLevel, RawPointerEventType.LeftButtonUp, point, RawInputModifiers.None);
    }

    public Task Fill(TextBox textBox, string text)
    {
        textBox.Focus();
        textBox.Text = text;
        return Task.CompletedTask;
    }

    private static bool HitTestTarget(TopLevel topLevel, Control target, Point point) =>
        topLevel.InputHitTest(point) is Visual hit
        && (hit == target || target.IsVisualAncestorOf(hit));

    private void SendPointer(
        TopLevel topLevel,
        RawPointerEventType type,
        Point point,
        RawInputModifiers modifiers)
    {
        var root = typeof(TopLevel)
            .GetProperty("InputRoot", BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(topLevel)!;
        var args = PointerConstructor.Invoke(
            [_mouseDevice, Timestamp(), root, type, point, modifiers]);
        var manager = typeof(Application)
            .GetProperty("InputManager", BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(Application.Current!)!;
        manager.GetType()
            .GetMethod("ProcessInput")!
            .Invoke(manager, [args]);
    }

    private static ulong Timestamp() => (ulong)Environment.TickCount64;
}
