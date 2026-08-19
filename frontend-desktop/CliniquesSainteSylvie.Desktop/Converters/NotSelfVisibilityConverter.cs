using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CliniquesSainteSylvie.Desktop.Converters;

/// <summary>
/// Visible unless the row's id matches the signed-in user's id — hides the activate/deactivate/
/// delete actions on the current user's own row (mirrors UsersPage.jsx's `u.id !== currentUser?.id` guard).
/// </summary>
public sealed class NotSelfVisibilityConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values is [int rowId, int currentUserId])
        {
            return rowId == currentUserId ? Visibility.Collapsed : Visibility.Visible;
        }

        return Visibility.Visible;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
