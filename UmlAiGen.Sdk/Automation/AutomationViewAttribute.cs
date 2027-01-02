namespace UmlAiGen.Sdk.Automation;

[AttributeUsage(AttributeTargets.Class)]
public sealed class AutomationViewAttribute(Type viewType) : Attribute
{
    public Type ViewType { get; } = viewType;
}
