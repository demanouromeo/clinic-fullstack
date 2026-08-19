using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.Services.Dialogs;

/// <summary>
/// ViewModel-to-Window pairs are registered once at startup (see App.xaml.cs) via Register,
/// rather than hardcoded in this file — keeps each module's own DI wiring self-contained instead
/// of forcing this file to reference every dialog ViewModel/Window type in the app.
/// </summary>
public sealed class DialogService(IServiceProvider serviceProvider) : IDialogService
{
    private readonly Dictionary<Type, Type> _windowsByViewModel = [];

    public void Register<TViewModel, TWindow>() where TWindow : Window =>
        _windowsByViewModel[typeof(TViewModel)] = typeof(TWindow);

    public bool? ShowDialog<TViewModel>(Action<TViewModel>? initialize = null) where TViewModel : notnull
    {
        var viewModel = serviceProvider.GetRequiredService<TViewModel>();
        initialize?.Invoke(viewModel);

        if (!_windowsByViewModel.TryGetValue(typeof(TViewModel), out var windowType))
        {
            throw new InvalidOperationException($"No dialog window registered for {typeof(TViewModel).Name}.");
        }

        var window = (Window)serviceProvider.GetRequiredService(windowType);
        window.DataContext = viewModel;
        window.Owner = Application.Current.MainWindow;

        if (viewModel is not DialogViewModelBase dialogViewModel)
        {
            return window.ShowDialog();
        }

        void OnCloseRequested(object? sender, bool result) => window.DialogResult = result;
        dialogViewModel.CloseRequested += OnCloseRequested;
        try
        {
            return window.ShowDialog();
        }
        finally
        {
            dialogViewModel.CloseRequested -= OnCloseRequested;
        }
    }
}
