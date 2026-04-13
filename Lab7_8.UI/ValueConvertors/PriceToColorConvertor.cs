using System.Globalization;

namespace Lab7_8.UI.ValueConvertors;

public class PriceToColorConvertor : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Выделение: если цена < 10000, цвет зеленый, иначе стандартный
        if (value is decimal price && price < 10000m)
            return Colors.LightGreen;
        return Colors.Transparent;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}