using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Profile;
using CliniquesSainteSylvie.Desktop.Views.Profile;

namespace CliniquesSainteSylvie.Desktop;

public partial class App
{
    private static partial void RegisterProfileModule(IServiceCollection services)
    {
        services.AddTransient<ProfileViewModel>();
        services.AddTransient<ProfileEditViewModel>();
        services.AddTransient<ChangePasswordViewModel>();
        services.AddTransient<ProfileEditWindow>();
        services.AddTransient<ChangePasswordWindow>();
    }

    private static partial void RegisterProfileDialogs(DialogService dialogService)
    {
        dialogService.Register<ProfileEditViewModel, ProfileEditWindow>();
        dialogService.Register<ChangePasswordViewModel, ChangePasswordWindow>();
    }
}
