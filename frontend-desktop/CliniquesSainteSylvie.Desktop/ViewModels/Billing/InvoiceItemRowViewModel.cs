using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Billing;

/// <summary>
/// One editable line of the invoice-creation form's items list (mirrors useFieldArray's row
/// shape in InvoicesPage.jsx). Picking a service auto-fills description/unit price, same as the
/// web form's applyService — done via a lookup delegate rather than a direct Services reference
/// so the row stays independently testable/constructable.
/// </summary>
public sealed partial class InvoiceItemRowViewModel(Func<int, ServiceDto?>? serviceLookup = null) : ObservableObject
{
    [ObservableProperty]
    private int? _serviceId;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private string _quantity = "1";

    [ObservableProperty]
    private string _unitPrice = "0";

    public int QuantityValue => int.TryParse(Quantity, NumberStyles.Integer, CultureInfo.InvariantCulture, out var q) ? q : 0;

    public int UnitPriceValue => int.TryParse(UnitPrice, NumberStyles.Integer, CultureInfo.InvariantCulture, out var p) ? p : 0;

    public int LineTotal => QuantityValue * UnitPriceValue;

    partial void OnQuantityChanged(string value) => OnPropertyChanged(nameof(LineTotal));

    partial void OnUnitPriceChanged(string value) => OnPropertyChanged(nameof(LineTotal));

    partial void OnServiceIdChanged(int? value)
    {
        if (value is int id && serviceLookup?.Invoke(id) is { } service)
        {
            Description = service.Name;
            UnitPrice = service.Price.ToString(CultureInfo.InvariantCulture);
        }
    }
}
