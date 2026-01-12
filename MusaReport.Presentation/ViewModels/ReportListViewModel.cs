using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Presentation.Common;
using MusaReport.Presentation.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels;

public partial class ReportListViewModel : ObservableObject
{
    private readonly ReportService _reports;
    private readonly ProfessionalService _professionals;
    private readonly ClientService _clients;

    private readonly Dictionary<Guid, string> _proNames = new();
    private readonly Dictionary<Guid, string> _clientNames = new();

    private List<ReportEntry> _loaded = new();

    [ObservableProperty] private string? errorMessage;

    public ObservableCollection<ReportListRow> Rows { get; } = new();
    public ObservableCollection<Option<Guid?>> ProfessionalFilterOptions { get; } = new();
    public ObservableCollection<ReportTotalsTile> TotalsTiles { get; } = new();

    public ObservableCollection<Option<ReportRangePreset>> FilterOptions { get; } = new();

    [ObservableProperty] private Option<Guid?>? selectedProfessionalFilter;
    [ObservableProperty] private Option<ReportRangePreset>? selectedFilterOption;

    [ObservableProperty] private DateTimeOffset fromDate = DateTimeOffset.Now;
    [ObservableProperty] private DateTimeOffset toDate = DateTimeOffset.Now;

    [ObservableProperty] private string resultsTitle = "";
    [ObservableProperty] private string rangeLabel = "Rango";
    [ObservableProperty] private string rangeValue = "";

    private bool _isLoading;
    private bool _applyingPreset;

    public ReportListViewModel(
        ReportService reports,
        ProfessionalService professionals,
        ClientService clients)
    {
        _reports = reports;
        _professionals = professionals;
        _clients = clients;

        BuildFilterOptions();
        SelectedFilterOption = FilterOptions.FirstOrDefault();
        ApplyPresetDates(SelectedFilterOption?.Value ?? ReportRangePreset.Today);
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (_isLoading) return;
        _isLoading = true;

        try
        {
            ErrorMessage = null;

            await LoadNameDictionariesAsync();
            await LoadProfessionalFilterOptionsAsync();
            await LoadRowsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            _isLoading = false;
        }
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        await LoadAsync();
    }

    partial void OnSelectedProfessionalFilterChanged(Option<Guid?>? value)
    {
        ApplyFiltersToRowsAndTotals();
    }

    partial void OnSelectedFilterOptionChanged(Option<ReportRangePreset>? value)
    {
        if (value is null) return;

        _applyingPreset = true;
        try
        {
            ApplyPresetDates(value.Value);
        }
        finally
        {
            _applyingPreset = false;
        }

        _ = LoadAsync();
    }

    partial void OnFromDateChanged(DateTimeOffset value)
    {
        if (_applyingPreset) return;

        SelectedFilterOption = FilterOptions.FirstOrDefault(x => x.Value == ReportRangePreset.Custom);
        UpdateRangeText();
        _ = LoadAsync();
    }

    partial void OnToDateChanged(DateTimeOffset value)
    {
        if (_applyingPreset) return;

        SelectedFilterOption = FilterOptions.FirstOrDefault(x => x.Value == ReportRangePreset.Custom);
        UpdateRangeText();
        _ = LoadAsync();
    }

    private void BuildFilterOptions()
    {
        FilterOptions.Clear();
        FilterOptions.Add(new Option<ReportRangePreset>(ReportRangePreset.Today, "Hoy"));
        FilterOptions.Add(new Option<ReportRangePreset>(ReportRangePreset.ThisWeek, "Semana"));
        FilterOptions.Add(new Option<ReportRangePreset>(ReportRangePreset.ThisMonth, "Mes"));
        FilterOptions.Add(new Option<ReportRangePreset>(ReportRangePreset.Custom, "Personalizado"));
    }

    private void ApplyPresetDates(ReportRangePreset preset)
    {
        var now = DateTimeOffset.Now.Date;

        if (preset == ReportRangePreset.Today)
        {
            FromDate = new DateTimeOffset(now);
            ToDate = new DateTimeOffset(now);
        }
        else if (preset == ReportRangePreset.ThisWeek)
        {
            var start = StartOfWeek(now, DayOfWeek.Monday);
            FromDate = new DateTimeOffset(start);
            ToDate = new DateTimeOffset(start.AddDays(6));
        }
        else if (preset == ReportRangePreset.ThisMonth)
        {
            var start = new DateTime(now.Year, now.Month, 1);
            var end = start.AddMonths(1).AddDays(-1);
            FromDate = new DateTimeOffset(start);
            ToDate = new DateTimeOffset(end);
        }

        UpdateRangeText();
    }

    private void UpdateRangeText()
    {
        RangeLabel = "Rango";
        RangeValue = $"{FromDate:dd/MM/yyyy} → {ToDate:dd/MM/yyyy}";
    }

    private static DateTime StartOfWeek(DateTime date, DayOfWeek startDay)
    {
        var diff = (7 + (date.DayOfWeek - startDay)) % 7;
        return date.AddDays(-1 * diff).Date;
    }

    private async Task LoadNameDictionariesAsync()
    {
        _proNames.Clear();
        _clientNames.Clear();

        var pros = await _professionals.GetAllAsync();
        foreach (var p in pros)
            _proNames[p.Id] = string.IsNullOrWhiteSpace(p.FullName) ? $"{p.FirstName} {p.LastName1}".Trim() : p.FullName;

        var clients = await _clients.GetAllAsync();
        foreach (var c in clients)
            _clientNames[c.Id] = string.IsNullOrWhiteSpace(c.FullName) ? $"{c.FirstName} {c.LastName1}".Trim() : c.FullName;
    }

    private Task LoadProfessionalFilterOptionsAsync()
    {
        ProfessionalFilterOptions.Clear();
        ProfessionalFilterOptions.Add(new Option<Guid?>(null, "Todos"));

        foreach (var kv in _proNames.OrderBy(x => x.Value))
            ProfessionalFilterOptions.Add(new Option<Guid?>(kv.Key, kv.Value));

        SelectedProfessionalFilter ??= ProfessionalFilterOptions.FirstOrDefault();
        return Task.CompletedTask;
    }

    private async Task LoadRowsAsync()
    {
        var from = DateOnly.FromDateTime(FromDate.DateTime.Date);
        var to = DateOnly.FromDateTime(ToDate.DateTime.Date);

        _loaded = (await _reports.GetByDateRangeAsync(from, to)).ToList();

        ResultsTitle = $"Registros: {from:yyyy-MM-dd} \u2192 {to:yyyy-MM-dd}";

        ApplyFiltersToRowsAndTotals();
    }

    private void ApplyFiltersToRowsAndTotals()
    {
        var from = DateOnly.FromDateTime(FromDate.DateTime.Date);
        var to = DateOnly.FromDateTime(ToDate.DateTime.Date);
        var proId = SelectedProfessionalFilter?.Value;

        var filtered = _loaded.Where(x =>
            x.ServiceDate >= from &&
            x.ServiceDate <= to &&
            (proId is null || x.ProfessionalId == proId.Value)).ToList();

        Rows.Clear();

        var culture = CultureInfo.GetCultureInfo("es-CO");

        foreach (var entry in filtered.OrderByDescending(x => x.ServiceDate).ThenBy(x => x.StartTime))
        {
            var proName = _proNames.TryGetValue(entry.ProfessionalId, out var pn) ? pn : "—";
            var clientName = _clientNames.TryGetValue(entry.ClientId, out var cn) ? cn : "—";

            var servicesText = entry.Services is null || entry.Services.Count == 0
                ? ""
                : string.Join(", ", entry.Services
                    .Select(s => s.ServiceNameSnapshot)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct());

            var duration = TimeSpan.FromMinutes(entry.TotalDurationMinutes);

            Rows.Add(new ReportListRow
            {
                Date = entry.ServiceDate.ToDateTime(TimeOnly.MinValue),
                DateText = entry.ServiceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Professional = proName,
                Client = clientName,
                Services = servicesText,
                StartTime = entry.StartTime.ToString("h:mm tt", culture),
                EndTime = entry.EndTime.ToString("h:mm tt", culture),
                Duration = FormatDuration(duration),
                TotalValue = entry.TotalValue.ToString("C0", culture),
                PaymentMethod = entry.PaymentMethod.ToSpanish(),
                BookingSource = entry.BookingSource.ToSpanish(),
                ProfessionalId = entry.ProfessionalId,
                ClientId = entry.ClientId,
                PaymentMethodEnum = entry.PaymentMethod,
                TotalValueDecimal = entry.TotalValue
            });
        }

        RebuildTotalsFromEntries(filtered);
    }

    private void RebuildTotalsFromEntries(IReadOnlyList<ReportEntry> entries)
    {
        TotalsTiles.Clear();

        var culture = CultureInfo.GetCultureInfo("es-CO");

        var total = entries.Sum(x => x.TotalValue);
        TotalsTiles.Add(new ReportTotalsTile { Title = "Total", Value = total.ToString("C0", culture) });

        AddPaymentTile(entries, PaymentMethod.Cash, "Total Efectivo", culture);
        AddPaymentTile(entries, PaymentMethod.NequiTransfer, "Total Nequi", culture);
        AddPaymentTile(entries, PaymentMethod.BancolombiaTransfer, "Total Bancolombia", culture);
        AddPaymentTile(entries, PaymentMethod.Card, "Total Tarjeta", culture);
    }

    private void AddPaymentTile(IReadOnlyList<ReportEntry> entries, PaymentMethod method, string title, CultureInfo culture)
    {
        var sum = entries.Where(x => x.PaymentMethod == method).Sum(x => x.TotalValue);
        TotalsTiles.Add(new ReportTotalsTile { Title = title, Value = sum.ToString("C0", culture) });
    }

    private static string FormatDuration(TimeSpan ts)
    {
        var totalHours = (int)ts.TotalHours;
        var minutes = ts.Minutes;

        if (totalHours <= 0)
            return $"{minutes} min";

        if (minutes <= 0)
            return $"{totalHours} h";

        return $"{totalHours} h {minutes} min";
    }
}

public enum ReportRangePreset
{
    Today = 0,
    ThisWeek = 1,
    ThisMonth = 2,
    Custom = 3
}