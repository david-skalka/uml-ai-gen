using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Refit;

namespace UmlAiGen.Services;

[ExcludeFromCodeCoverage]
public static class ApiExceptionExtensions
{
    public static IReadOnlyList<string> Get400Error(this ApiException exception)
    {
        if (string.IsNullOrWhiteSpace(exception.Content))
            return [exception.Message];

        try
        {
            using var doc = JsonDocument.Parse(exception.Content);
            var root = doc.RootElement;
            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                var list = new List<string>();
                foreach (var prop in errors.EnumerateObject())
                {
                    if (prop.Value.ValueKind != JsonValueKind.Array)
                        continue;
                    foreach (var item in prop.Value.EnumerateArray())
                    {
                        var text = item.GetString();
                        if (!string.IsNullOrWhiteSpace(text))
                            list.Add(text);
                    }
                }

                if (list.Count > 0)
                    return list;
            }

            if (root.TryGetProperty("message", out var message))
            {
                var text = message.GetString();
                if (!string.IsNullOrWhiteSpace(text))
                    return [text];
            }

            if (root.TryGetProperty("title", out var title))
            {
                var text = title.GetString();
                if (!string.IsNullOrWhiteSpace(text))
                    return [text];
            }
        }
        catch (JsonException)
        {
        }

        return [exception.Message];
    }
}