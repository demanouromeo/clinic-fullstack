using System.Windows.Controls;
using CliniquesSainteSylvie.Desktop.ViewModels.Auth;

namespace CliniquesSainteSylvie.Desktop.Views.Auth;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
    }

    // PasswordBox.Password is deliberately not a bindable DependencyProperty (security guard
    // against binding leaking a password into memory/logs via the binding engine) — pushing
    // the value into the ViewModel by hand on change is the standard WPF pattern for this.
    private void PasswordInput_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm && sender is PasswordBox box)
        {
            vm.Password = box.Password;
        }
    }

    // Reveal/hide toggle: PasswordBox and a plain TextBox occupy the same Grid cell, only one
    // visible at a time. Toggling copies the current value across so neither view goes stale,
    // then moves focus + caret to the newly-visible box.
    private void TogglePasswordVisibility_Changed(object sender, System.Windows.RoutedEventArgs e)
    {
        if (TogglePasswordVisibilityButton.IsChecked == true)
        {
            PasswordVisibleInput.Text = PasswordInput.Password;
            PasswordInput.Visibility = System.Windows.Visibility.Collapsed;
            PasswordVisibleInput.Visibility = System.Windows.Visibility.Visible;
            PasswordVisibleInput.Focus();
            PasswordVisibleInput.CaretIndex = PasswordVisibleInput.Text.Length;
            System.Windows.Automation.AutomationProperties.SetName(TogglePasswordVisibilityButton, "Masquer le mot de passe");
        }
        else
        {
            PasswordInput.Password = PasswordVisibleInput.Text;
            PasswordVisibleInput.Visibility = System.Windows.Visibility.Collapsed;
            PasswordInput.Visibility = System.Windows.Visibility.Visible;
            PasswordInput.Focus();
            System.Windows.Automation.AutomationProperties.SetName(TogglePasswordVisibilityButton, "Afficher le mot de passe");
        }
    }

    private void PasswordVisibleInput_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (DataContext is LoginViewModel vm && PasswordVisibleInput.Visibility == System.Windows.Visibility.Visible)
        {
            vm.Password = PasswordVisibleInput.Text;
        }
    }
}
