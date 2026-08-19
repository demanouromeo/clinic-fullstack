using System.Windows;
using CliniquesSainteSylvie.Desktop.ViewModels.Profile;

namespace CliniquesSainteSylvie.Desktop.Views.Profile;

public partial class ChangePasswordWindow : Window
{
    public ChangePasswordWindow()
    {
        InitializeComponent();
    }

    private void CurrentPasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is ChangePasswordViewModel vm)
        {
            vm.CurrentPassword = CurrentPasswordInput.Password;
        }
    }

    private void NewPasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is ChangePasswordViewModel vm)
        {
            vm.NewPassword = NewPasswordInput.Password;
        }
    }

    private void ConfirmPasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is ChangePasswordViewModel vm)
        {
            vm.ConfirmPassword = ConfirmPasswordInput.Password;
        }
    }
}
