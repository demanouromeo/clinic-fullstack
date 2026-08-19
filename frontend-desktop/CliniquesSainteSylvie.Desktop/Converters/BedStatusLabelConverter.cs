using System.Globalization;
using System.Windows.Data;

namespace CliniquesSainteSylvie.Desktop.Converters;

/// <summary>Mirrors i18n's wards.status.* keys (fr.json).</summary>
public sealed class BedStatusLabelConverter : IValueConverter
{
    private static readonly Dictionary<string, string> Labels = new()
    {
        ["available"] = "Disponible",
        ["occupied"] = "Occupé",
        ["maintenance"] = "Maintenance",
        ["out_of_service"] = "Hors service",
    };

    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture) =>
        value is string status && Labels.TryGetValue(status, out var label) ? label : value ?? string.Empty;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
