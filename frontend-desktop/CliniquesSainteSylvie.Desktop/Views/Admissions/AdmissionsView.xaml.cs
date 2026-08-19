using System.Windows.Controls;
using System.Windows.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.ViewModels.Admissions;

namespace CliniquesSainteSylvie.Desktop.Views.Admissions;

public partial class AdmissionsView : UserControl
{
    public AdmissionsView()
    {
        InitializeComponent();
    }

    private void AdmissionsView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is AdmissionsViewModel vm && vm.LoadCommand.CanExecute(null))
        {
            vm.LoadCommand.Execute(null);
        }
    }

    private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is AdmissionsViewModel vm && sender is DataGrid { SelectedItem: AdmissionDto admission })
        {
            vm.OpenDetailCommand.Execute(admission);
        }
    }
}
