using System.Globalization;
using System.Windows.Data;

namespace CliniquesSainteSylvie.Desktop.Converters;

/// <summary>Mirrors formatDateTime: null -> "—", else medium date + short time (fr-FR-styled by default).</summary>
public sealed class LocalizedDateTimeConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not DateTimeOffset dto)
        {
            return "—";
        }

        return dto.LocalDateTime.ToString("d MMMM yyyy 'à' HH:mm", CultureInfo.CurrentUICulture);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
