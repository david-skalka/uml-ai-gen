using System.Globalization;
using Avalonia.Data.Converters;

namespace UmlAiGen.Converters;

public sealed class EqualsStringConverter : IValueConverter
{
    public static readonly EqualsStringConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return parameter is string expected &&
               value is string actual &&
               string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}