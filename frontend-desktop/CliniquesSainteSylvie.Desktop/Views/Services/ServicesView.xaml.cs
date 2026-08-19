using System.Windows.Controls;
using CliniquesSainteSylvie.Desktop.ViewModels.Services;

namespace CliniquesSainteSylvie.Desktop.Views.Services;

public partial class ServicesView : UserControl
{
    public ServicesView()
    {
        InitializeComponent();
    }

    private void ServicesView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is ServicesViewModel vm && vm.LoadCommand.CanExecute(null))
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
