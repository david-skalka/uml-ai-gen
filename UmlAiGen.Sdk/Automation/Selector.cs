using System.Linq.Expressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.VisualTree;

namespace UmlAiGen.Sdk.Automation;

public sealed class PropertySelector(AvaloniaProperty property, Func<object?, bool> match) : ISelector
{
    public AvaloniaProperty Property => property;

    public Control Find(Visual root) =>
        root.GetVisualDescendants().OfType<Control>()
            .Where(c => property.OwnerType.IsInstanceOfType(c))
            .Single(c => match(c.GetValue(property)));
}

public sealed class BindingPathSelector<TVm>(AvaloniaProperty property, Expression<Func<TVm, object?>> bound) : ISelector
    where TVm : class
{
    public AvaloniaProperty Property => property;

    public Control Find(Visual root)
    {
        var member = ExpressionMemberName(bound.Body);
        return root.GetVisualDescendants().OfType<Control>()
            .Single(c => BindingOperations.GetBindingExpressionBase(c, property) is { } expression
                         && (string)expression.GetType().GetProperty("Description")!.GetValue(expression)! == member);
    }

    private static string ExpressionMemberName(Expression body) =>
        body switch
        {
            MemberExpression member => member.Member.Name,
            UnaryExpression { Operand: MemberExpression member } => member.Member.Name,
            _ => throw new ArgumentException($"Unsupported expression: {body}")
        };
}
