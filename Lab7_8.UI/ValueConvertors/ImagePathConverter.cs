using System.Globalization;

namespace Lab7_8.UI.ValueConvertors;

public class ImagePathConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string? path = value as string;

        if (string.IsNullOrEmpty(path) || path == "default_image.jpg" || (!path.Contains("/") && !path.Contains("\\")))
        {
            return "dotnet_bot.png"; 
        }

        try
        {
            if (Path.IsPathRooted(path) && File.Exists(path))
            {
                return path;
            }
        }
        catch
        {
        }

        return "dotnet_bot.png";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
}