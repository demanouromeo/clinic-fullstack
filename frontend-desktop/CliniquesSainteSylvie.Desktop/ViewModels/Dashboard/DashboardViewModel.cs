using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Dashboard;

/// <summary>
/// KPI tiles + next-appointments list (v1) plus the trailing-12-month/current-snapshot charts
/// fed by DashboardController's "charts" payload — mirrors DashboardPage.jsx's 7 recharts charts,
/// rendered here with LiveCharts2 (WPF has no browser-style charting primitive to reuse).
/// </summary>
public sealed partial class DashboardViewModel(DashboardApi dashboardApi) : ViewModelBase
{
    private static readonly CultureInfo FrenchCulture = CultureInfo.GetCultureInfo("fr-FR");

    // Mirrors the COLORS map in frontend/src/pages/DashboardPage.jsx, sampled from Brushes.xaml.
    private static readonly SKColor GreenColor = SKColor.Parse("#1F9D55");
    private static readonly SKColor MagentaColor = SKColor.Parse("#C0389C");
    private static readonly SKColor BlueColor = SKColor.Parse("#2F6FED");
    private static readonly SKColor RedColor = SKColor.Parse("#DC2626");
    private static readonly SKColor AmberColor = SKColor.Parse("#F59E0B");
    private static readonly SKColor GrayColor = SKColor.Parse("#9CA3AF");

    [ObservableProperty]
    private DashboardDto? _data;

    [ObservableProperty]
    private ISeries[] _patientsSeries = [];

    [ObservableProperty]
    private Axis[] _patientsXAxes = [];

    [ObservableProperty]
    private ISeries[] _revenueSeries = [];

    [ObservableProperty]
    private Axis[] _revenueXAxes = [];

    [ObservableProperty]
    private ISeries[] _appointmentsSeries = [];

    [ObservableProperty]
    private Axis[] _appointmentsXAxes = [];

    [ObservableProperty]
    private ISeries[] _appointmentsStatusPieSeries = [];

    [ObservableProperty]
    private ISeries[] _bedsByWardSeries = [];

    [ObservableProperty]
    private Axis[] _bedsByWardXAxes = [];

    [ObservableProperty]
    private ISeries[] _admissionsDeliveriesSeries = [];

    [ObservableProperty]
    private Axis[] _admissionsDeliveriesXAxes = [];

    [ObservableProperty]
    private ISeries[] _labImagingSeries = [];

    [ObservableProperty]
    private Axis[] _labImagingXAxes = [];

    [ObservableProperty]
    private ISeries[] _medicationsStockSeries = [];

    [ObservableProperty]
    private Axis[] _medicationsStockXAxes = [];

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Data = await dashboardApi.GetAsync();
            BuildCharts(Data.Charts);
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

    private void BuildCharts(DashboardChartsDto charts)
    {
        var months = charts.PatientsMonthly.Select(m => FormatMonth(m.Month)).ToArray();
        var monthsAxis = new Axis[] { new() { Labels = months, TextSize = 11 } };

        PatientsSeries =
        [
            new LineSeries<int>
            {
                Name = "Patients",
                Values = charts.PatientsMonthly.Select(m => m.Count).ToArray(),
                Stroke = new SolidColorPaint(BlueColor, 2),
                GeometryStroke = new SolidColorPaint(BlueColor, 2),
                GeometrySize = 0,
                Fill = null,
            },
        ];
        PatientsXAxes = monthsAxis;

        RevenueSeries =
        [
            new LineSeries<int>
            {
                Name = "Recettes",
                Values = charts.RevenueMonthly.Select(m => m.Amount).ToArray(),
                Stroke = new SolidColorPaint(GreenColor, 2),
                GeometryStroke = new SolidColorPaint(GreenColor, 2),
                GeometrySize = 0,
                Fill = null,
            },
        ];
        RevenueXAxes = monthsAxis;

        AppointmentsSeries =
        [
            new StackedColumnSeries<int> { Name = "Terminés", Values = charts.AppointmentsMonthly.Select(m => m.Completed).ToArray(), Fill = new SolidColorPaint(GreenColor) },
            new StackedColumnSeries<int> { Name = "Annulés", Values = charts.AppointmentsMonthly.Select(m => m.Cancelled).ToArray(), Fill = new SolidColorPaint(RedColor) },
            new StackedColumnSeries<int> { Name = "Absences", Values = charts.AppointmentsMonthly.Select(m => m.NoShow).ToArray(), Fill = new SolidColorPaint(AmberColor) },
            new StackedColumnSeries<int> { Name = "Planifiés", Values = charts.AppointmentsMonthly.Select(m => m.Scheduled).ToArray(), Fill = new SolidColorPaint(BlueColor) },
        ];
        AppointmentsXAxes = monthsAxis;

        AppointmentsStatusPieSeries =
        [
            new PieSeries<int> { Name = "Terminés", Values = [charts.AppointmentsMonthly.Sum(m => m.Completed)], Fill = new SolidColorPaint(GreenColor) },
            new PieSeries<int> { Name = "Annulés", Values = [charts.AppointmentsMonthly.Sum(m => m.Cancelled)], Fill = new SolidColorPaint(RedColor) },
            new PieSeries<int> { Name = "Absences", Values = [charts.AppointmentsMonthly.Sum(m => m.NoShow)], Fill = new SolidColorPaint(AmberColor) },
            new PieSeries<int> { Name = "Planifiés", Values = [charts.AppointmentsMonthly.Sum(m => m.Scheduled)], Fill = new SolidColorPaint(BlueColor) },
        ];

        BedsByWardSeries =
        [
            new ColumnSeries<int> { Name = "Disponibles", Values = charts.BedsByWard.Select(w => w.Available).ToArray(), Fill = new SolidColorPaint(GreenColor) },
            new ColumnSeries<int> { Name = "Occupés", Values = charts.BedsByWard.Select(w => w.Occupied).ToArray(), Fill = new SolidColorPaint(MagentaColor) },
        ];
        BedsByWardXAxes = [new Axis { Labels = charts.BedsByWard.Select(w => w.Ward).ToArray(), TextSize = 11 }];

        AdmissionsDeliveriesSeries =
        [
            new ColumnSeries<int> { Name = "Hospitalisations", Values = charts.AdmissionsDeliveriesMonthly.Select(m => m.Admissions).ToArray(), Fill = new SolidColorPaint(BlueColor) },
            new ColumnSeries<int> { Name = "Accouchements", Values = charts.AdmissionsDeliveriesMonthly.Select(m => m.Deliveries).ToArray(), Fill = new SolidColorPaint(MagentaColor) },
        ];
        AdmissionsDeliveriesXAxes = monthsAxis;

        LabImagingSeries =
        [
            new ColumnSeries<int> { Name = "Labo", Values = charts.LabImagingMonthly.Select(m => m.LabOrders).ToArray(), Fill = new SolidColorPaint(GreenColor) },
            new ColumnSeries<int> { Name = "Imagerie", Values = charts.LabImagingMonthly.Select(m => m.ImagingOrders).ToArray(), Fill = new SolidColorPaint(BlueColor) },
        ];
        LabImagingXAxes = monthsAxis;

        MedicationsStockSeries =
        [
            new ColumnSeries<int> { Name = "Stock", Values = charts.MedicationsStock.Select(m => m.StockQuantity).ToArray(), Fill = new SolidColorPaint(BlueColor) },
            new ColumnSeries<int> { Name = "Seuil bas", Values = charts.MedicationsStock.Select(m => m.LowStockThreshold).ToArray(), Fill = new SolidColorPaint(GrayColor) },
        ];
        MedicationsStockXAxes = [new Axis { Labels = charts.MedicationsStock.Select(m => m.Name).ToArray(), LabelsRotation = 20, TextSize = 10 }];
    }

    private static string FormatMonth(string ym) =>
        DateTime.TryParseExact(ym, "yyyy-MM", FrenchCulture, DateTimeStyles.None, out var date)
            ? date.ToString("MMM yy", FrenchCulture)
            : ym;
}
