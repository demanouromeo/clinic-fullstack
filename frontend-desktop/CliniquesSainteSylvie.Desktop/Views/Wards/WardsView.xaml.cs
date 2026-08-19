using System.Windows.Controls;
using CliniquesSainteSylvie.Desktop.ViewModels.Wards;

namespace CliniquesSainteSylvie.Desktop.Views.Wards;

public partial class WardsView : UserControl
{
    public WardsView()
    {
        InitializeComponent();
    }

    private void WardsView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is WardsViewModel vm && vm.LoadCommand.CanExecute(null))
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
