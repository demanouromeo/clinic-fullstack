using System.Windows.Controls;
using CliniquesSainteSylvie.Desktop.ViewModels.Appointments;

namespace CliniquesSainteSylvie.Desktop.Views.Appointments;

public partial class AppointmentsView : UserControl
{
    public AppointmentsView()
    {
        InitializeComponent();
    }

    private void AppointmentsView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is AppointmentsViewModel vm && vm.LoadCommand.CanExecute(null))
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
