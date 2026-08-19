using System.Windows;
using CliniquesSainteSylvie.Desktop.ViewModels;

namespace CliniquesSainteSylvie.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
