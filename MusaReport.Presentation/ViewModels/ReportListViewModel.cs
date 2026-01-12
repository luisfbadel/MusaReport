using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels;

public enum ReportRangePreset
{
    Today,
    ThisWeek,
    ThisMonth,
    CustomRange
}

public sealed record Option<T>(T Value, string Display);

public sealed class ReportListRow
{
    public string Date { get; init; } = "";
    public string Start { get; init; } = "";
    public string End { get; init; } = "";
    public string Professional { get; init; } = "";
    public string Client { get; init; } = "";
    public string Services { get; init; } = "";
    public string Duration { get; init; } = "";
    public string Total { get; init; } = "";
    public string Payment { get; init; } = "";
    public string Booking { get; init; } = "";
    public string CreatedAt { get; init; } = "";
}

public partial class ReportListViewModel : ObservableObject
{
    private readonly ReportService _reports;

    [ObservableProperty] private string? errorMessage;

    public ObservableCollection<ReportListRow> Rows { get; } = new();

    public IReadOnlyList<Option<ReportRangePreset>> FilterOptions { get; } = new[]
    {
        new Option<ReportRangePreset>(ReportRangePreset.Today, "Hoy"),
        new Option<ReportRangePreset>(ReportRangePreset.ThisWeek, "Semana"),
        new Option<ReportRangePreset>(ReportRangePreset.ThisMonth, "Mes"),
        new Option<ReportRangePreset>(ReportRangePreset.CustomRange, "Entre fechas"),
    };

    [ObservableProperty] private Option<ReportRangePreset>? selectedFilterOption;

    [ObservableProperty] private DateTimeOffset fromDate = DateTimeOffset.Now;
    [ObservableProperty] private DateTimeOffset toDate = DateTimeOffset.Now;

    [ObservableProperty] private string rangeLabel = "Rango";
    [ObservableProperty] private string rangeValue = "";

    [ObservableProperty] private string resultsTitle = "";

    private bool _suppressAutoSwitch;

    public ReportListViewModel(ReportService reports)
    {
        _reports = reports;
        SelectedFilterOption = FilterOptions[0];
        ApplyPresetDates(ReportRangePreset.Today);
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (SelectedFilterOption is null)
            SelectedFilterOption = FilterOptions[0];

        ApplyPresetDates(SelectedFilterOption.Value);
        await RefreshAsync();
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        ErrorMessage = null;

        try
        {
            var from = DateOnly.FromDateTime(FromDate.DateTime.Date);
            var to = DateOnly.FromDateTime(ToDate.DateTime.Date);

            if (to < from)
            {
                ErrorMessage = "La fecha 'Hasta' no puede ser menor que 'Desde'.";
                return;
            }

            ResultsTitle = $"Registros: {from:yyyy-MM-dd} → {to:yyyy-MM-dd}";

            // OJO: este método debe existir en tu ReportService.
            var list = await _reports.GetByDateRangeAsync(from, to);

            Rows.Clear();
            foreach (var r in list.OrderByDescending(x => x.ServiceDate).ThenByDescending(x => x.StartTime))
                Rows.Add(Map(r));
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    partial void OnSelectedFilterOptionChanged(Option<ReportRangePreset>? value)
    {
        if (value is null) return;

        ApplyPresetDates(value.Value);
        _ = RefreshAsync();
    }

    partial void OnFromDateChanged(DateTimeOffset value)
    {
        if (_suppressAutoSwitch) return;
        SwitchToCustomRangeIfNeeded();
        _ = RefreshAsync();
    }

    partial void OnToDateChanged(DateTimeOffset value)
    {
        if (_suppressAutoSwitch) return;
        SwitchToCustomRangeIfNeeded();
        _ = RefreshAsync();
    }

    private void SwitchToCustomRangeIfNeeded()
    {
        if (SelectedFilterOption?.Value is ReportRangePreset.CustomRange)
            return;

        SelectedFilterOption = FilterOptions.First(x => x.Value == ReportRangePreset.CustomRange);
    }

    private void ApplyPresetDates(ReportRangePreset preset)
    {
        _suppressAutoSwitch = true;

        try
        {
            var now = DateTime.Now;
            var today = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, TimeSpan.Zero);

            switch (preset)
            {
                case ReportRangePreset.Today:
                    FromDate = today;
                    ToDate = today;
                    RangeLabel = "Hoy";
                    RangeValue = today.Date.ToString("D", CultureInfo.CurrentCulture);
                    break;

                case ReportRangePreset.ThisWeek:
                    var dow = (int)now.DayOfWeek; // Sunday=0
                    var mondayDelta = dow == 0 ? -6 : (1 - dow);
                    var monday = now.Date.AddDays(mondayDelta);
                    var sunday = monday.AddDays(6);

                    FromDate = new DateTimeOffset(monday);
                    ToDate = new DateTimeOffset(sunday);

                    RangeLabel = "Semana";
                    RangeValue = $"{monday:dd MMM} - {sunday:dd MMM yyyy}";
                    break;

                case ReportRangePreset.ThisMonth:
                    var first = new DateTime(now.Year, now.Month, 1);
                    var last = first.AddMonths(1).AddDays(-1);

                    FromDate = new DateTimeOffset(first);
                    ToDate = new DateTimeOffset(last);

                    RangeLabel = "Mes";
                    RangeValue = first.ToString("MMMM yyyy", CultureInfo.CurrentCulture);
                    break;

                case ReportRangePreset.CustomRange:
                    RangeLabel = "Entre fechas";
                    RangeValue = $"{FromDate.DateTime.Date:dd MMM yyyy} - {ToDate.DateTime.Date:dd MMM yyyy}";
                    break;
            }
        }
        finally
        {
            _suppressAutoSwitch = false;
        }
    }

    private static ReportListRow Map(ReportEntry r)
    {
        static string To12h(TimeOnly t)
        {
            var dt = DateTime.Today.Add(t.ToTimeSpan());
            var s = dt.ToString("h:mm tt", CultureInfo.InvariantCulture); // 3:30 PM
            return s.Replace("AM", "a. m.").Replace("PM", "p. m.");
        }

        static string DurationHm(int totalMinutes)
        {
            var h = totalMinutes / 60;
            var m = totalMinutes % 60;
            if (h <= 0) return $"{m} min";
            if (m == 0) return $"{h} h";
            return $"{h} h {m} min";
        }

        // SIN navegación ServiceCatalog: mostramos cantidad
        var servicesText = r.Services is null || r.Services.Count == 0
            ? ""
            : $"{r.Services.Count} servicio(s)";

        return new ReportListRow
        {
            Date = r.ServiceDate.ToString("yyyy-MM-dd"),
            Start = To12h(r.StartTime),
            End = To12h(r.EndTime),
            Professional = r.ProfessionalId.ToString(),
            Client = r.ClientId.ToString(),
            Services = servicesText,
            Duration = DurationHm(r.TotalDurationMinutes),
            Total = $"$ {r.TotalValue:N0} COP",
            Payment = r.PaymentMethod.ToString(),
            Booking = r.BookingSource.ToString(),
            CreatedAt = r.CreatedAt.ToString("yyyy-MM-dd HH:mm")
        };
    }
}
