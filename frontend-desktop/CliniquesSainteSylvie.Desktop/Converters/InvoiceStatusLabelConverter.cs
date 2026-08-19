using System.Globalization;
using System.Windows.Data;

namespace CliniquesSainteSylvie.Desktop.Converters;

/// <summary>Mirrors i18n's billing.status.* keys (fr.json).</summary>
public sealed class InvoiceStatusLabelConverter : IValueConverter
{
    private static readonly Dictionary<string, string> Labels = new()
    {
        ["unpaid"] = "Impayée",
        ["partial"] = "Partielle",
        ["paid"] = "Payée",
        ["cancelled"] = "Annulée",
    };

    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture) =>
        value is string status && Labels.TryGetValue(status, out var label) ? label : value ?? string.Empty;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
