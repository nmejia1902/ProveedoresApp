using System.Globalization;

namespace ProveedoresApp.Converters;

public class BooleanToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isNew && parameter is string param)
        {
            var options = param.Split('|');
            return isNew ? options[0] : options[1];
        }
        return "Guardar";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
