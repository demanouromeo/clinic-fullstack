using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Users;

public sealed partial class UserFormViewModel(UsersApi usersApi, RolesApi rolesApi) : DialogViewModelBase
{
    private int? _userId;

    [ObservableProperty]
    private string _title = "Nouvel utilisateur";

    [ObservableProperty]
    private ObservableCollection<string> _roles = [];

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string? _phone;

    [ObservableProperty]
    private string? _role;

    [ObservableProperty]
    private string _password = string.Empty;

    public bool IsEdit => _userId is not null;

    public void InitializeForCreate()
    {
        _userId = null;
        Title = "Nouvel utilisateur";
        Name = string.Empty;
        Email = string.Empty;
        Phone = null;
        Role = null;
        Password = string.Empty;
        OnPropertyChanged(nameof(IsEdit));
        _ = LoadRolesAsync();
    }

    public void InitializeForEdit(UserDto user)
    {
        _userId = user.Id;
        Title = user.Name;
        Name = user.Name;
        Email = user.Email;
        Phone = user.Phone;
        Role = user.Roles.FirstOrDefault();
        Password = string.Empty;
        OnPropertyChanged(nameof(IsEdit));
        _ = LoadRolesAsync();
    }

    private async Task LoadRolesAsync()
    {
        try
        {
            Roles = new ObservableCollection<string>(await rolesApi.GetAllAsync());
        }
        catch (Exception ex)
        {
            ApplyServerError(ex);
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Role))
        {
            ErrorMessage = "Le nom, l'e-mail et le rôle sont obligatoires.";
            return;
        }

        if (_userId is null && Password.Length < 8)
        {
            ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            if (_userId is int id)
            {
                var payload = new
                {
                    name = Name.Trim(),
                    email = Email.Trim(),
                    phone = string.IsNullOrWhiteSpace(Phone) ? null : Phone,
                    role = Role,
                    password = string.IsNullOrWhiteSpace(Password) ? null : Password,
                };
                await usersApi.UpdateAsync(id, payload);
            }
            else
            {
                var payload = new
                {
                    name = Name.Trim(),
                    email = Email.Trim(),
                    phone = string.IsNullOrWhiteSpace(Phone) ? null : Phone,
                    role = Role,
                    password = Password,
                };
                await usersApi.CreateAsync(payload);
            }

            RequestClose(true);
        }
        catch (Exception ex)
        {
            ApplyServerError(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Cancel() => RequestClose(false);
}
