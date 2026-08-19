using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CliniquesSainteSylvie.Desktop.Common;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.Services.Navigation;
using CliniquesSainteSylvie.Desktop.ViewModels.Appointments;
using CliniquesSainteSylvie.Desktop.ViewModels.Billing;
using CliniquesSainteSylvie.Desktop.ViewModels.Consultations;
using CliniquesSainteSylvie.Desktop.ViewModels.Dashboard;
using CliniquesSainteSylvie.Desktop.ViewModels.Patients;
using CliniquesSainteSylvie.Desktop.ViewModels.Profile;
using CliniquesSainteSylvie.Desktop.ViewModels.Services;
using CliniquesSainteSylvie.Desktop.ViewModels.Wards;
using CliniquesSainteSylvie.Desktop.ViewModels.Admissions;
using CliniquesSainteSylvie.Desktop.ViewModels.Users;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Shell;

/// <summary>
/// Authenticated-app chrome: permission-gated sidebar (mirrors Layout.jsx's navItems) around
/// the INavigationService-driven content region. Also owns logout and reacts to
/// SessionExpiredMessage — both end the session and raise LoggedOut so MainWindowViewModel
/// can swap the root content back to a fresh LoginView.
/// </summary>
public sealed partial class ShellViewModel : ObservableObject, IRecipient<SessionExpiredMessage>
{
    private readonly AuthApi _authApi;
    private readonly ISessionService _session;
    private readonly IDialogService _dialogService;

    public INavigationService Navigation { get; }
    public ObservableCollection<NavItemViewModel> NavItems { get; }

    public string UserName => _session.CurrentUser?.Name ?? string.Empty;
    public string UserRole => _session.CurrentUser?.Roles.FirstOrDefault() ?? string.Empty;

    public event EventHandler? LoggedOut;

    public ShellViewModel(AuthApi authApi, ISessionService session, INavigationService navigation, IDialogService dialogService)
    {
        _authApi = authApi;
        _session = session;
        _dialogService = dialogService;
        Navigation = navigation;

        NavItems =
        [
            new NavItemViewModel { Label = "Tableau de bord", Glyph = IconGlyphs.Dashboard, ViewModelType = typeof(DashboardViewModel) },
            new NavItemViewModel { Label = "Patients", Glyph = IconGlyphs.Patients, Permission = Permissions.PatientsView, ViewModelType = typeof(PatientsViewModel), IsVisible = session.Can(Permissions.PatientsView) },
            new NavItemViewModel { Label = "Rendez-vous", Glyph = IconGlyphs.Appointments, Permission = Permissions.AppointmentsView, ViewModelType = typeof(AppointmentsViewModel), IsVisible = session.Can(Permissions.AppointmentsView) },
            new NavItemViewModel { Label = "Consultations", Glyph = IconGlyphs.Consultations, Permission = Permissions.ConsultationsView, ViewModelType = typeof(ConsultationsViewModel), IsVisible = session.Can(Permissions.ConsultationsView) },
            new NavItemViewModel { Label = "Hospitalisations", Glyph = IconGlyphs.Admissions, Permission = Permissions.AdmissionsView, ViewModelType = typeof(AdmissionsViewModel), IsVisible = session.Can(Permissions.AdmissionsView) },
            new NavItemViewModel { Label = "Services & lits", Glyph = IconGlyphs.Wards, ViewModelType = typeof(WardsViewModel) },
            new NavItemViewModel { Label = "Prestations", Glyph = IconGlyphs.Services, ViewModelType = typeof(ServicesViewModel) },
            new NavItemViewModel { Label = "Facturation", Glyph = IconGlyphs.Billing, Permission = Permissions.InvoicesView, ViewModelType = typeof(InvoicesViewModel), IsVisible = session.Can(Permissions.InvoicesView) },
            new NavItemViewModel { Label = "Personnel", Glyph = IconGlyphs.Users, Permission = Permissions.UsersManage, ViewModelType = typeof(UsersViewModel), IsVisible = session.Can(Permissions.UsersManage) },
        ];

        WeakReferenceMessenger.Default.RegisterAll(this);
    }

    [RelayCommand]
    private void Initialize()
    {
        Navigation.NavigateTo<DashboardViewModel>();
        SelectNavItem(NavItems[0]);
    }

    [RelayCommand]
    private void NavigateToItem(NavItemViewModel item)
    {
        Navigation.NavigateTo(item.ViewModelType);
        SelectNavItem(item);
    }

    private void SelectNavItem(NavItemViewModel selected)
    {
        foreach (var item in NavItems)
        {
            item.IsActive = ReferenceEquals(item, selected);
        }
    }

    /// <summary>
    /// Profile isn't a permission-gated sidebar item (every authenticated user has one) — reached
    /// instead via the "Mon profil" link next to Déconnexion, mirroring the web app's header
    /// avatar dropdown rather than being just another NavItem.
    /// </summary>
    [RelayCommand]
    private void OpenProfile()
    {
        Navigation.NavigateTo<ProfileViewModel>();
        SelectNavItem(null!);
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        try
        {
            await _authApi.DesktopLogoutAsync();
        }
        catch
        {
            // Best-effort — proceed with local cleanup even if the server call fails
            // (e.g. no network), so the user is never stuck signed-in-looking.
        }

        await EndSessionAsync();
    }

    public void Receive(SessionExpiredMessage message) => _ = EndSessionAsync();

    private async Task EndSessionAsync()
    {
        await _session.ClearAsync();
        WeakReferenceMessenger.Default.UnregisterAll(this);
        LoggedOut?.Invoke(this, EventArgs.Empty);
    }
}
