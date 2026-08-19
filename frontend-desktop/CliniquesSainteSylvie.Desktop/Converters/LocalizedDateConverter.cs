using System.Globalization;
using System.Windows.Data;

namespace CliniquesSainteSylvie.Desktop.Converters;

/// <summary>Mirrors formatDate: null -> "—", else a medium date with no time-of-day component.</summary>
public sealed class LocalizedDateConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            DateOnly date => date.ToDateTime(TimeOnly.MinValue).ToString("d MMMM yyyy", CultureInfo.CurrentUICulture),
            DateTimeOffset dto => dto.LocalDateTime.ToString("d MMMM yyyy", CultureInfo.CurrentUICulture),
            _ => "—",
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
