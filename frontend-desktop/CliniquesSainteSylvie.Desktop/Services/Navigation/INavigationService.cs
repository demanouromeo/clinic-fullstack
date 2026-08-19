using System.ComponentModel;

namespace CliniquesSainteSylvie.Desktop.Services.Navigation;

/// <summary>
/// Swaps the Shell's content region by resolving the requested ViewModel from DI — the
/// corresponding View is picked up via an implicit DataTemplate keyed on the ViewModel's type
/// (see App.xaml), matching the React app's Modal-vs-separate-route split: list/dashboard
/// "pages" navigate here, while create/edit/detail flows open as separate dialog windows via
/// IDialogService instead.
/// </summary>
public interface INavigationService : INotifyPropertyChanged
{
    object? CurrentViewModel { get; }

    void NavigateTo<TViewModel>() where TViewModel : notnull;
    void NavigateTo(Type viewModelType);
}
