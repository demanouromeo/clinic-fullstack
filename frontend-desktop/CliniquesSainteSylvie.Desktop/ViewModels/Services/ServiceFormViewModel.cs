using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Services;

public sealed partial class ServiceFormViewModel(ServicesApi servicesApi) : DialogViewModelBase
{
    private int? _serviceId;

    [ObservableProperty]
    private string _title = "Nouvelle prestation";

    [ObservableProperty]
    private string _code = string.Empty;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string? _category;

    [ObservableProperty]
    private string _price = string.Empty;

    public void InitializeForCreate()
    {
        _serviceId = null;
        Title = "Nouvelle prestation";
        Code = string.Empty;
        Name = string.Empty;
        Category = null;
        Price = string.Empty;
    }

    public void InitializeForEdit(ServiceDto service)
    {
        _serviceId = service.Id;
        Title = service.Name;
        Code = service.Code;
        Name = service.Name;
        Category = service.Category;
        Price = service.Price.ToString(CultureInfo.InvariantCulture);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Code) || string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Le code et la désignation sont obligatoires.";
            return;
        }

        if (!int.TryParse(Price, NumberStyles.Integer, CultureInfo.InvariantCulture, out var price) || price < 0)
        {
            ErrorMessage = "Veuillez indiquer un prix valide.";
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
                category = string.IsNullOrWhiteSpace(Category) ? null : Category,
                price,
            };

            if (_serviceId is int id)
            {
                await servicesApi.UpdateAsync(id, payload);
            }
            else
            {
                await servicesApi.CreateAsync(payload);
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
