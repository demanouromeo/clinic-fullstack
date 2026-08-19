namespace CliniquesSainteSylvie.Desktop.Services.Dialogs;

/// <summary>
/// Opens a create/edit/detail ViewModel in its paired dialog Window (registered in
/// DialogService's WindowsByViewModel map) — the create/edit/detail counterpart to
/// INavigationService's content-region swapping for list/dashboard pages.
/// </summary>
public interface IDialogService
{
    /// <summary>
    /// Resolves a fresh TViewModel from DI, runs <paramref name="initialize"/> on it (e.g. to
    /// pass an id or seed edit values), then shows its paired Window modally. Returns the result
    /// passed to the ViewModel's RequestClose (true = saved/confirmed, false = cancelled, null =
    /// closed via the window chrome).
    /// </summary>
    bool? ShowDialog<TViewModel>(Action<TViewModel>? initialize = null) where TViewModel : notnull;
}
