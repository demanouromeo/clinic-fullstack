using System.Windows.Controls;
using CliniquesSainteSylvie.Desktop.ViewModels.Profile;

namespace CliniquesSainteSylvie.Desktop.Views.Profile;

public partial class ProfileView : UserControl
{
    public ProfileView()
    {
        InitializeComponent();
    }

    private void ProfileView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is ProfileViewModel vm && vm.LoadCommand.CanExecute(null))
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
