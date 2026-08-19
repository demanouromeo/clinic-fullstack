using System.Globalization;
using System.Windows.Data;

namespace CliniquesSainteSylvie.Desktop.Converters;

/// <summary>Mirrors i18n's appointments.status.* keys (fr.json).</summary>
public sealed class AppointmentStatusLabelConverter : IValueConverter
{
    private static readonly Dictionary<string, string> Labels = new()
    {
        ["scheduled"] = "Planifié",
        ["confirmed"] = "Confirmé",
        ["completed"] = "Terminé",
        ["cancelled"] = "Annulé",
        ["no_show"] = "Absent",
    };

    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture) =>
        value is string status && Labels.TryGetValue(status, out var label) ? label : value ?? string.Empty;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
