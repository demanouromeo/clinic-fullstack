using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Admissions;
using CliniquesSainteSylvie.Desktop.Views.Admissions;

namespace CliniquesSainteSylvie.Desktop;

public partial class App
{
    private static partial void RegisterAdmissionsModule(IServiceCollection services)
    {
        services.AddTransient<AdmissionsViewModel>();
        services.AddTransient<AdmissionFormViewModel>();
        services.AddTransient<AdmissionDetailViewModel>();
        services.AddTransient<AdmissionFormWindow>();
        services.AddTransient<AdmissionDetailWindow>();
    }

    private static partial void RegisterAdmissionsDialogs(DialogService dialogService)
    {
        dialogService.Register<AdmissionFormViewModel, AdmissionFormWindow>();
        dialogService.Register<AdmissionDetailViewModel, AdmissionDetailWindow>();
    }
}
