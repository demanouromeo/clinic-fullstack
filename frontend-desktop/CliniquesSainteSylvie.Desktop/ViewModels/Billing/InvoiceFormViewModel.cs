using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Billing;

public sealed partial class InvoiceFormViewModel : DialogViewModelBase
{
    private readonly InvoicesApi _invoicesApi;
    private readonly ServicesApi _servicesApi;

    [ObservableProperty]
    private int? _patientId;

    [ObservableProperty]
    private ObservableCollection<InvoiceItemRowViewModel> _items = [];

    [ObservableProperty]
    private ObservableCollection<ServiceDto> _services = [];

    [ObservableProperty]
    private string _discount = "0";

    public int Subtotal => Items.Sum(i => i.LineTotal);

    public int Total => Math.Max(0, Subtotal - (int.TryParse(Discount, NumberStyles.Integer, CultureInfo.InvariantCulture, out var d) ? d : 0));

    public InvoiceFormViewModel(InvoicesApi invoicesApi, ServicesApi servicesApi)
    {
        _invoicesApi = invoicesApi;
        _servicesApi = servicesApi;
    }

    public void Initialize()
    {
        PatientId = null;
        Discount = "0";
        Items = [];
        AddItem();
        _ = LoadServicesAsync();
    }

    partial void OnDiscountChanged(string value) => OnPropertyChanged(nameof(Total));

    private async Task LoadServicesAsync()
    {
        try
        {
            Services = new ObservableCollection<ServiceDto>(await _servicesApi.GetAllAsync());
        }
        catch (Exception ex)
        {
            ApplyServerError(ex);
        }
    }

    [RelayCommand]
    private void AddItem()
    {
        var row = new InvoiceItemRowViewModel(id => Services.FirstOrDefault(s => s.Id == id));
        row.PropertyChanged += Row_PropertyChanged;
        Items.Add(row);
        RecomputeTotals();
    }

    [RelayCommand]
    private void RemoveItem(InvoiceItemRowViewModel row)
    {
        if (Items.Count <= 1)
        {
            return;
        }

        row.PropertyChanged -= Row_PropertyChanged;
        Items.Remove(row);
        RecomputeTotals();
    }

    private void Row_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(InvoiceItemRowViewModel.LineTotal))
        {
            RecomputeTotals();
        }
    }

    private void RecomputeTotals()
    {
        OnPropertyChanged(nameof(Subtotal));
        OnPropertyChanged(nameof(Total));
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (PatientId is null)
        {
            ErrorMessage = "Veuillez sélectionner un patient.";
            return;
        }

        if (Items.Count == 0 || Items.Any(i => string.IsNullOrWhiteSpace(i.Description) || i.QuantityValue < 1))
        {
            ErrorMessage = "Chaque article doit avoir une description et une quantité valide.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var payload = new
            {
                patient_id = PatientId,
                discount = int.TryParse(Discount, NumberStyles.Integer, CultureInfo.InvariantCulture, out var discount) ? discount : 0,
                items = Items.Select(i => new
                {
                    service_id = i.ServiceId,
                    description = i.Description.Trim(),
                    quantity = i.QuantityValue,
                    unit_price = i.UnitPriceValue,
                }).ToList(),
            };

            await _invoicesApi.CreateAsync(payload);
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
