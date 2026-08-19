using CommunityToolkit.Mvvm.ComponentModel;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Shell;

/// <summary>
/// Mirrors frontend/src/components/Layout.jsx's navItems array — same routes/permission
/// gates (Phase-1-relevant subset only), Segoe Fluent Icons glyph instead of no icon at all.
/// </summary>
public sealed partial class NavItemViewModel : ObservableObject
{
    public required string Label { get; init; }
    public required string Glyph { get; init; }
    public string? Permission { get; init; }
    public required Type ViewModelType { get; init; }

    /// <summary>Computed once at construction from ISessionService.Can(Permission) — see ShellViewModel.</summary>
    public bool IsVisible { get; init; } = true;

    [ObservableProperty]
    private bool _isActive;
}
