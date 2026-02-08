using System.Globalization;
using Avalonia.Data.Converters;

namespace MediatRPad.Avalonia.Settings;

/// <summary>
/// Converter that returns true if the value equals a specific string.
/// </summary>
public class StringEqualsConverter : IValueConverter
{
    public string CompareValue { get; set; } = string.Empty;

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string stringValue)
        {
            return stringValue.Equals(CompareValue, StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

