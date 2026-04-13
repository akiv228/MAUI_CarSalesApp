using System.Globalization;

namespace Lab7_8.UI.ValueConvertors;

public class YearToStringConvertor : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is int year ? $"{year} г." : string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string str && int.TryParse(str.Replace(" г.", ""), out int year)) return year;
        return 0;
    }
}