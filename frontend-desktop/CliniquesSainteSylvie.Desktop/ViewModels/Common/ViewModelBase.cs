using CommunityToolkit.Mvvm.ComponentModel;
using CliniquesSainteSylvie.Desktop.Services.Api;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Common;

public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    /// <summary>
    /// Bridges a caught ApiException onto ErrorMessage — one code path for every form's
    /// save/submit failure, whether it's a Laravel validation 422 (field errors joined into
    /// one message) or a bare form-level message (e.g. "invalid credentials",
    /// "payment amount exceeds balance due").
    /// </summary>
    protected void ApplyServerError(Exception ex)
    {
        ErrorMessage = ex switch
        {
            ApiException { Error.Errors.Count: > 0 } apiEx => string.Join(" ", apiEx.Error!.Errors!.Values.SelectMany(v => v)),
            ApiException apiEx => apiEx.Error?.Message ?? apiEx.Message,
            _ => ex.Message,
        };
    }
}
