using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Wards;

public sealed partial class WardFormViewModel(WardsApi wardsApi) : DialogViewModelBase
{
    private int? _wardId;

    [ObservableProperty]
    private string _title = "Nouveau service";

    [ObservableProperty]
    private string _code = string.Empty;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string? _description;

    public void InitializeForCreate()
    {
        _wardId = null;
        Title = "Nouveau service";
        Code = string.Empty;
        Name = string.Empty;
        Description = null;
    }

    public void InitializeForEdit(WardDto ward)
    {
        _wardId = ward.Id;
        Title = ward.Name;
        Code = ward.Code;
        Name = ward.Name;
        Description = ward.Description;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Code) || string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Le code et la désignation sont obligatoires.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var payload = new
            {
                code = Code.Trim(),
                name = Name.Trim(),
                description = string.IsNullOrWhiteSpace(Description) ? null : Description,
            };

            if (_wardId is int id)
            {
                await wardsApi.UpdateAsync(id, payload);
            }
            else
            {
                await wardsApi.CreateAsync(payload);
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
