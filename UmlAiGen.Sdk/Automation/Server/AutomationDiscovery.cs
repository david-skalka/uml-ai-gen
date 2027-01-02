using System.Reflection;
using System.Text.Json.Serialization;
using JetBrains.Annotations;

namespace UmlAiGen.Sdk.Automation.Server;


public sealed class AutomationParameterInfo
{
    [UsedImplicitly] public string Name { get; init; } = string.Empty;

    [UsedImplicitly] public string Type { get; init; } = string.Empty;
}


public sealed class AutomationMethodInfo
{
    public string Name { get; init; } = string.Empty;

    [UsedImplicitly] public string Returns { get; init; } = string.Empty;

    [UsedImplicitly] public IReadOnlyList<AutomationParameterInfo> Parameters { get; init; } = [];

    [JsonIgnore] public MethodInfo Method { get; init; } = null!;
}


public sealed class AutomationInfo
{
    public string Name { get; init; } = string.Empty;

    public string View { get; init; } = string.Empty;

    public IReadOnlyList<AutomationMethodInfo> Methods { get; init; } = [];

    [JsonIgnore] public Type AutomationType { get; init; } = null!;

    [JsonIgnore] public Type ViewType { get; init; } = null!;

    [JsonIgnore] public Type ViewModelType { get; init; } = null!;
}

public static class AutomationDiscovery
{
    public static AutomationInfo Get(Type automationType)
    {
        var viewType = ViewType(automationType);
        return new AutomationInfo
        {
            Name = automationType.Name,
            View = viewType.Name,
            Methods = Methods(automationType),
            AutomationType = automationType,
            ViewType = viewType,
            ViewModelType = ViewModelType(automationType)
        };
    }

    private static Type ViewType(Type automationType) =>
        automationType.GetCustomAttribute<AutomationViewAttribute>()!.ViewType;

    private static Type ViewModelType(Type automationType) =>
        automationType.GetConstructors()
            .Single()
            .GetParameters()
            .Single()
            .ParameterType
            .GetGenericArguments()[1];

    private static List<AutomationMethodInfo> Methods(Type automationType) =>
        [.. automationType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName)
            .Select(m => new AutomationMethodInfo
            {
                Name = m.Name,
                Returns = ReturnTypeName(m.ReturnType),
                Parameters = [.. m.GetParameters()
                    .Select(p => new AutomationParameterInfo
                    {
                        Name = p.Name!,
                        Type = TypeName(p.ParameterType)
                    })],
                Method = m
            })];

    private static string ReturnTypeName(Type returnType) =>
        returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Task<>)
            ? TypeName(returnType.GetGenericArguments()[0])
            : "void";

    private static string TypeName(Type type) => type switch
    {
        _ when type == typeof(string) => "string",
        _ when type == typeof(int) => "int",
        _ when type == typeof(bool) => "bool",
        _ when type == typeof(double) => "double",
        _ when type == typeof(long) => "long",
        _ => type.Name
    };
}
