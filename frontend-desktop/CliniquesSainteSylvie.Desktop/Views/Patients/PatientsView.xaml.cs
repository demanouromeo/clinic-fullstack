using System.Windows.Controls;
using System.Windows.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.ViewModels.Patients;

namespace CliniquesSainteSylvie.Desktop.Views.Patients;

public partial class PatientsView : UserControl
{
    public PatientsView()
    {
        InitializeComponent();
    }

    private void PatientsView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is PatientsViewModel vm && vm.LoadCommand.CanExecute(null))
        {
            vm.LoadCommand.Execute(null);
        }
    }

    private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is PatientsViewModel vm && sender is DataGrid { SelectedItem: PatientDto patient })
        {
            vm.OpenDetailCommand.Execute(patient);
        }
    }
}
