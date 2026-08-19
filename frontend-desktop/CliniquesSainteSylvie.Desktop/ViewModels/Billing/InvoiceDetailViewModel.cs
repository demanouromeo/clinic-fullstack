using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using CliniquesSainteSylvie.Desktop.Common;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Billing;

public sealed partial class InvoiceDetailViewModel(InvoicesApi invoicesApi, ISessionService session) : DialogViewModelBase
{
    private int _invoiceId;

    [ObservableProperty]
    private InvoiceDto? _invoice;

    [ObservableProperty]
    private string _paymentAmount = string.Empty;

    [ObservableProperty]
    private string _paymentMethod = "cash";

    public bool CanRecordPayment => session.Can(Permissions.PaymentsManage);

    public void Initialize(int invoiceId) => _ = LoadAsync(invoiceId);

    private async Task LoadAsync(int invoiceId)
    {
        _invoiceId = invoiceId;
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Invoice = await invoicesApi.GetAsync(invoiceId);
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
    private async Task RecordPaymentAsync()
    {
        if (!int.TryParse(PaymentAmount, out var amount) || amount < 1)
        {
            ErrorMessage = "Veuillez indiquer un montant valide.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var payload = new { amount, method = PaymentMethod };
            Invoice = await invoicesApi.RecordPaymentAsync(_invoiceId, payload);
            PaymentAmount = string.Empty;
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
    private async Task DownloadPdfAsync()
    {
        if (Invoice is null)
        {
            return;
        }

        try
        {
            var bytes = await invoicesApi.GetPdfBytesAsync(_invoiceId);
            var dialog = new SaveFileDialog
            {
                FileName = $"facture-{Invoice.InvoiceNumber}.pdf",
                Filter = "PDF (*.pdf)|*.pdf",
            };

            if (dialog.ShowDialog() == true)
            {
                await File.WriteAllBytesAsync(dialog.FileName, bytes);
            }
        }
        catch (Exception ex)
        {
            ApplyServerError(ex);
        }
    }

    [RelayCommand]
    private void Close() => RequestClose();
}
