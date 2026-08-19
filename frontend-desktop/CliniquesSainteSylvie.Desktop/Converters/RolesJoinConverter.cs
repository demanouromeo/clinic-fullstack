using System.Collections;
using System.Globalization;
using System.Windows.Data;

namespace CliniquesSainteSylvie.Desktop.Converters;

/// <summary>Mirrors {u.roles?.join(', ')} in UsersPage.jsx.</summary>
public sealed class RolesJoinConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture) =>
        value is IEnumerable roles and not string ? string.Join(", ", roles.Cast<object>()) : value ?? string.Empty;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
