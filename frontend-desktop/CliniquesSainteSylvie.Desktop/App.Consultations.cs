using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Consultations;
using CliniquesSainteSylvie.Desktop.Views.Consultations;

namespace CliniquesSainteSylvie.Desktop;

public partial class App
{
    private static partial void RegisterConsultationsModule(IServiceCollection services)
    {
        services.AddTransient<ConsultationsViewModel>();
        services.AddTransient<ConsultationFormViewModel>();
        services.AddTransient<ConsultationFormWindow>();
    }

    private static partial void RegisterConsultationsDialogs(DialogService dialogService)
    {
        dialogService.Register<ConsultationFormViewModel, ConsultationFormWindow>();
    }
}
