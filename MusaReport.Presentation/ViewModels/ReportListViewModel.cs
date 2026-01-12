using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using MusaReport.Presentation.Common;
using MusaReport.Presentation.Models;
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

public partial class ReportListViewModel : ObservableObject
{
    private readonly ReportService _reports;
    private readonly ProfessionalService _professionals;
    private readonly ClientService _clients;

    private Dictionary<Guid, string> _proNames = new();
    private Dictionary<Guid, string> _clientNames = new();

    [ObservableProperty] private string? errorMessage;

    public ObservableCollection<ReportListRow> Rows { get; } = new();

    public IReadOnlyList<Option<ReportRangePreset>> FilterOptions { get; } = new[]
    {
        new Option<ReportRangePreset>(ReportRangePreset.Today, "Hoy"),
        new Option<ReportRangePreset>(ReportRangePreset.ThisWeek, "Semana"),
        new Option<ReportRangePreset>(ReportRangePreset.ThisMonth, "Mes"),
        new Option<ReportRangePreset>(ReportRangePreset.CustomRange, "Entre fechas"),
    };

    public ObservableCollection<Option<Guid?>> ProfessionalOptions { get; } = new();

    [ObservableProperty] private Option<ReportRangePreset>? selectedFilterOption;
    [ObservableProperty] private Option<Guid?>? selectedProfessionalOption;

    [ObservableProperty] private DateTimeOffset fromDate = DateTimeOffset.Now;
    [ObservableProperty] private DateTimeOffset toDate = DateTimeOffset.Now;

    [ObservableProperty] private string rangeLabel = "Rango";
    [ObservableProperty] private string rangeValue = "";

    [ObservableProperty] private string resultsTitle = "";

    private bool _suppressAutoSwitch;

    public ReportListViewModel(
        ReportService reports,
        ProfessionalService professionals,
        ClientService clients)
    {
        _reports = reports;
        _professionals = professionals;
        _clients = clients;

        SelectedFilterOption = FilterOptions[0];
        ApplyPresetDates(ReportRangePreset.Today);
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        ErrorMessage = null;

        try
        {
            var pros = await _professionals.GetAllAsync();
            _proNames = pros.ToDictionary(x => x.Id, x => x.FullName);

            ProfessionalOptions.Clear();
            ProfessionalOptions.Add(new Option<Guid?>(null, "Todos"));
            foreach (var p in pros.OrderBy(x => x.FullName))
                ProfessionalOptions.Add(new Option<Guid?>(p.Id, p.FullName));

            SelectedProfessionalOption ??= ProfessionalOptions.FirstOrDefault();

            var clients = await _clients.GetAllAsync();
            _clientNames = clients.ToDictionary(x => x.Id, x => x.FullName);

            await RefreshAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        ErrorMessage = null;

        try
        {
            if (SelectedFilterOption is null)
                SelectedFilterOption = FilterOptions[0];

            var from = DateOnly.FromDateTime(FromDate.DateTime.Date);
            var to = DateOnly.FromDateTime(ToDate.DateTime.Date);

            if (to < from)
            {
                ErrorMessage = "La fecha 'Hasta' no puede ser menor que 'Desde'.";
                return;
            }

            ResultsTitle = $"Registros: {from:yyyy-MM-dd} → {to:yyyy-MM-dd}";

            var list = await _reports.GetByDateRangeAsync(from, to);

            var proFilterId = SelectedProfessionalOption?.Value;
            if (proFilterId is Guid pid)
                list = list.Where(x => x.ProfessionalId == pid).ToList();

            Rows.Clear();
            foreach (var r in list.OrderByDescending(x => x.ServiceDate).ThenByDescending(x => x.StartTime))
                Rows.Add(Map(r));

            ApplyPresetDates(SelectedFilterOption.Value);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    partial void OnSelectedProfessionalOptionChanged(Option<Guid?>? value)
        => _ = RefreshAsync();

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
        if (SelectedFilterOption?.Value == ReportRangePreset.CustomRange)
            return;

        SelectedFilterOption = FilterOptions.First(x => x.Value == ReportRangePreset.CustomRange);
    }

    private void ApplyPresetDates(ReportRangePreset preset)
    {
        _suppressAutoSwitch = true;

        try
        {
            var now = DateTime.Now;
            var offset = DateTimeOffset.Now.Offset;
            var today = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, offset);

            switch (preset)
            {
                case ReportRangePreset.Today:
                    FromDate = today;
                    ToDate = today;
                    RangeLabel = "Hoy";
                    RangeValue = today.Date.ToString("D", CultureInfo.CurrentCulture);
                    break;

                case ReportRangePreset.ThisWeek:
                    var dow = (int)now.DayOfWeek;
                    var mondayDelta = dow == 0 ? -6 : (1 - dow);
                    var monday = now.Date.AddDays(mondayDelta);
                    var sunday = monday.AddDays(6);

                    FromDate = new DateTimeOffset(monday, offset);
                    ToDate = new DateTimeOffset(sunday, offset);

                    RangeLabel = "Semana";
                    RangeValue = $"{monday:dd MMM} - {sunday:dd MMM yyyy}";
                    break;

                case ReportRangePreset.ThisMonth:
                    var first = new DateTime(now.Year, now.Month, 1);
                    var last = first.AddMonths(1).AddDays(-1);

                    FromDate = new DateTimeOffset(first, offset);
                    ToDate = new DateTimeOffset(last, offset);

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

    private ReportListRow Map(ReportEntry r)
    {
        static string To12h(TimeOnly t)
        {
            var dt = DateTime.Today.Add(t.ToTimeSpan());
            var s = dt.ToString("h:mm tt", CultureInfo.InvariantCulture);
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

        var proName = _proNames.TryGetValue(r.ProfessionalId, out var pn) ? pn : r.ProfessionalId.ToString();
        var clientName = _clientNames.TryGetValue(r.ClientId, out var cn) ? cn : r.ClientId.ToString();

        var services = r.Services is null || r.Services.Count == 0
            ? ""
            : string.Join(", ",
                r.Services.Select(s => s.ServiceNameSnapshot)
                          .Where(x => !string.IsNullOrWhiteSpace(x)));

        if (string.IsNullOrWhiteSpace(services) && r.Services?.Count > 0)
            services = $"{r.Services.Count} servicio(s)";

        return new ReportListRow
        {
            Date = r.ServiceDate.ToDateTime(TimeOnly.MinValue),
            DateText = r.ServiceDate.ToString("yyyy-MM-dd"),
            Professional = proName,
            Client = clientName,
            Services = services,
            StartTime = To12h(r.StartTime),
            EndTime = To12h(r.EndTime),
            Duration = DurationHm(r.TotalDurationMinutes),
            TotalValue = $"$ {r.TotalValue:N0} COP",
            PaymentMethod = r.PaymentMethod.ToSpanish(),
            BookingSource = r.BookingSource.ToSpanish()
        };
    }
}