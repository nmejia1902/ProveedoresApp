using System.Globalization;

namespace ProveedoresApp.Converters;

public class MessageToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string message)
        {
            if (message.Contains("Error") || message.Contains("eliminar"))
                return Colors.Red;
            if (message.Contains("correctamente"))
                return Colors.Green;
        }
        return Colors.Black;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
