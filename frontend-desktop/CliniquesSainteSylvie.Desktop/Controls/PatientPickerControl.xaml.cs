using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;

namespace CliniquesSainteSylvie.Desktop.Controls;

/// <summary>
/// Search-and-select autocomplete for choosing a patient — mirrors
/// frontend/src/components/PatientPicker.jsx (query -> GET /patients?search=... -> pick a
/// suggestion). Instantiated directly by the XAML parser (not resolved via DI, since it's a
/// plain UserControl), so it lazily resolves PatientsApi from App.Services on first use rather
/// than through constructor injection.
/// </summary>
public partial class PatientPickerControl : UserControl
{
    public static readonly DependencyProperty SelectedPatientIdProperty =
        DependencyProperty.Register(nameof(SelectedPatientId), typeof(int?), typeof(PatientPickerControl),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public int? SelectedPatientId
    {
        get => (int?)GetValue(SelectedPatientIdProperty);
        set => SetValue(SelectedPatientIdProperty, value);
    }

    private readonly DispatcherTimer _debounce = new() { Interval = TimeSpan.FromMilliseconds(300) };
    private PatientsApi? _patientsApi;
    private bool _suppressTextChanged;

    public PatientPickerControl()
    {
        InitializeComponent();
        _debounce.Tick += async (_, _) =>
        {
            _debounce.Stop();
            await SearchAsync();
        };
    }

    private PatientsApi PatientsApi => _patientsApi ??= App.Services.GetRequiredService<PatientsApi>();

    private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
    {
        if (ResultsList.Items.Count > 0)
        {
            ResultsPopup.IsOpen = true;
        }
    }

    private void SearchBox_LostFocus(object sender, RoutedEventArgs e) => ResultsPopup.IsOpen = false;

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_suppressTextChanged)
        {
            return;
        }

        SelectedPatientId = null;
        _debounce.Stop();

        if (SearchBox.Text.Trim().Length == 0)
        {
            ResultsPopup.IsOpen = false;
            return;
        }

        _debounce.Start();
    }

    private async Task SearchAsync()
    {
        var query = SearchBox.Text.Trim();
        if (query.Length == 0)
        {
            return;
        }

        try
        {
            var results = await PatientsApi.SearchAsync(query);
            ResultsList.ItemsSource = results;
            ResultsPopup.IsOpen = results.Count > 0;
        }
        catch
        {
            // Best-effort autocomplete — a transient search failure just yields no suggestions,
            // the user can retry by typing further rather than seeing a hard error mid-form.
        }
    }

    // Deliberately Preview + MouseLeftButtonDown (not Up, not SelectedItem/SelectionChanged):
    // clicking a ListBoxItem normally shifts keyboard focus onto it as part of the item's own
    // down-handling, which fires SearchBox_LostFocus and closes the popup before an Up-based or
    // SelectedItem-based handler ever gets to read the click — the popup disappears and nothing
    // gets selected. Handling this on the ListBox's Preview (tunneling) pass runs before the
    // ListBoxItem's own handling, so we hit-test for the clicked item ourselves and mark the
    // event handled, which stops focus from ever moving off SearchBox in the first place.
    private void ResultsList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is not DependencyObject source || FindAncestor<ListBoxItem>(source) is not { } item
            || item.DataContext is not PatientDto patient)
        {
            return;
        }

        SelectedPatientId = patient.Id;
        _suppressTextChanged = true;
        SearchBox.Text = $"{patient.FullName} ({patient.PatientNumber})";
        SearchBox.CaretIndex = SearchBox.Text.Length;
        _suppressTextChanged = false;
        ResultsPopup.IsOpen = false;
        e.Handled = true;
    }

    private static T? FindAncestor<T>(DependencyObject current) where T : DependencyObject
    {
        while (current is not null)
        {
            if (current is T match)
            {
                return match;
            }

            current = VisualTreeHelper.GetParent(current);
        }

        return null;
    }
}
