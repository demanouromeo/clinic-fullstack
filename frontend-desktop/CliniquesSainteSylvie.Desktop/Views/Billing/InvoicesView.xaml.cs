using System.Windows.Controls;
using System.Windows.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.ViewModels.Billing;

namespace CliniquesSainteSylvie.Desktop.Views.Billing;

public partial class InvoicesView : UserControl
{
    public InvoicesView()
    {
        InitializeComponent();
    }

    private void InvoicesView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is InvoicesViewModel vm && vm.LoadCommand.CanExecute(null))
        {
            vm.LoadCommand.Execute(null);
        }
    }

    private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is InvoicesViewModel vm && sender is DataGrid { SelectedItem: InvoiceDto invoice })
        {
            vm.OpenDetailCommand.Execute(invoice);
        }
    }
}
