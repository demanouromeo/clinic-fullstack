using System.Globalization;
using System.Windows.Data;

namespace CliniquesSainteSylvie.Desktop.Converters;

public sealed class BoolToOuiNonConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? "Oui" : "Non";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
