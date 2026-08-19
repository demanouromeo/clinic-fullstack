using System.Globalization;
using System.Windows.Data;

namespace CliniquesSainteSylvie.Desktop.Converters;

/// <summary>
/// Mirrors frontend/src/lib/format.js's formatFcfa: null -> "—", else grouped integer + " FCFA"
/// (XAF has no minor unit). Locale-aware (CultureInfo.CurrentUICulture, defaulting fr-FR) rather
/// than the web app's hardcoded fr-FR-regardless-of-UI-language quirk — see plan §"design defaults".
/// </summary>
public sealed class FcfaConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null)
        {
            return "—";
        }

        var amount = System.Convert.ToInt64(value, CultureInfo.InvariantCulture);
        return string.Format(CultureInfo.CurrentUICulture, "{0:N0} FCFA", amount);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
