using System.Windows.Controls;
using CliniquesSainteSylvie.Desktop.ViewModels.Consultations;

namespace CliniquesSainteSylvie.Desktop.Views.Consultations;

public partial class ConsultationsView : UserControl
{
    public ConsultationsView()
    {
        InitializeComponent();
    }

    private void ConsultationsView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is ConsultationsViewModel vm && vm.LoadCommand.CanExecute(null))
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
