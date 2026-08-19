namespace CliniquesSainteSylvie.Desktop.ViewModels.Common;

/// <summary>
/// Base for any ViewModel hosted in a dialog Window via IDialogService (forms and read-only
/// detail viewers alike). RequestClose raises CloseRequested, which DialogService wires to the
/// hosting Window's DialogResult — setting DialogResult on a Window shown via ShowDialog closes
/// it and unblocks the caller's ShowDialog() call in one step.
/// </summary>
public abstract partial class DialogViewModelBase : ViewModelBase
{
    public event EventHandler<bool>? CloseRequested;

    protected void RequestClose(bool result = true) => CloseRequested?.Invoke(this, result);
}
