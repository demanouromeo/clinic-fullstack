using System.Windows.Controls;
using CliniquesSainteSylvie.Desktop.ViewModels.Shell;

namespace CliniquesSainteSylvie.Desktop.Views.Shell;

public partial class ShellView : UserControl
{
    public ShellView()
    {
        InitializeComponent();
    }

    private void ShellView_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is ShellViewModel vm && vm.InitializeCommand.CanExecute(null))
        {
            vm.InitializeCommand.Execute(null);
        }
    }
}
