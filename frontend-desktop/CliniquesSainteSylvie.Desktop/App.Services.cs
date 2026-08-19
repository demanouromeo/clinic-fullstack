using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Services;
using CliniquesSainteSylvie.Desktop.Views.Services;

namespace CliniquesSainteSylvie.Desktop;

public partial class App
{
    private static partial void RegisterServicesModule(IServiceCollection services)
    {
        services.AddTransient<ServicesViewModel>();
        services.AddTransient<ServiceFormViewModel>();
        services.AddTransient<ServiceFormWindow>();
    }

    private static partial void RegisterServicesDialogs(DialogService dialogService)
    {
        dialogService.Register<ServiceFormViewModel, ServiceFormWindow>();
    }
}
