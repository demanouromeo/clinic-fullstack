using System.Windows;
using CliniquesSainteSylvie.Desktop.ViewModels.Users;

namespace CliniquesSainteSylvie.Desktop.Views.Users;

public partial class UserFormWindow : Window
{
    public UserFormWindow()
    {
        InitializeComponent();
    }

    private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is UserFormViewModel vm)
        {
            vm.Password = PasswordInput.Password;
        }
    }
}
