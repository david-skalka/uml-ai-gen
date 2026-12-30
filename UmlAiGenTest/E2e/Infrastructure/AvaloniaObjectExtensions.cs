using Avalonia;
using Avalonia.Data;

namespace UmlAiGenTest.E2e.Infrastructure;

internal static class AvaloniaObjectExtensions
{
    public static bool IsBoundTo(this AvaloniaObject target, AvaloniaProperty property, string member)
    {
        var expression = BindingOperations.GetBindingExpressionBase(target, property);
        if (expression is null)
            return false;

        var path = (string)expression.GetType().GetProperty("Description")!.GetValue(expression)!;
        return path == member;
    }
}
