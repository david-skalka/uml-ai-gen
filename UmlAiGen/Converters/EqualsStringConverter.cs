using System.Globalization;
using Avalonia.Data.Converters;

namespace UmlAiGen.Converters;

public sealed class EqualsStringConverter : IValueConverter
{
    public static readonly EqualsStringConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var actual = value as string;
        var expected = parameter as string;
        if (expected is null)
            return false;

        return string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}