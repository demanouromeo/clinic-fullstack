using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

namespace CliniquesSainteSylvie.Desktop.Services.Navigation;

public sealed partial class NavigationService(IServiceProvider serviceProvider) : ObservableObject, INavigationService
{
    [ObservableProperty]
    private object? _currentViewModel;

    public void NavigateTo<TViewModel>() where TViewModel : notnull => NavigateTo(typeof(TViewModel));

    public void NavigateTo(Type viewModelType) => CurrentViewModel = serviceProvider.GetRequiredService(viewModelType);
}
