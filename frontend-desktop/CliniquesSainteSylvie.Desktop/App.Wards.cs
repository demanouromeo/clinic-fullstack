using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Wards;
using CliniquesSainteSylvie.Desktop.Views.Wards;

namespace CliniquesSainteSylvie.Desktop;

public partial class App
{
    private static partial void RegisterWardsModule(IServiceCollection services)
    {
        services.AddTransient<WardsViewModel>();
        services.AddTransient<WardFormViewModel>();
        services.AddTransient<BedsManagementViewModel>();
        services.AddTransient<WardFormWindow>();
        services.AddTransient<BedsManagementWindow>();
    }

    private static partial void RegisterWardsDialogs(DialogService dialogService)
    {
        dialogService.Register<WardFormViewModel, WardFormWindow>();
        dialogService.Register<BedsManagementViewModel, BedsManagementWindow>();
    }
}
