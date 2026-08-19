using System.Windows.Controls;
using CliniquesSainteSylvie.Desktop.ViewModels.Users;

namespace CliniquesSainteSylvie.Desktop.Views.Users;

public partial class UsersView : UserControl
{
    public UsersView()
    {
        InitializeComponent();
    }

    private void UsersView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is UsersViewModel vm && vm.LoadCommand.CanExecute(null))
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
