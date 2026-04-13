using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using MusaReport.Presentation.Models;
using MusaReport.Presentation.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels;

public partial class CommissionsViewModel : ObservableObject
{
    private readonly ReportService _reports;
    private readonly ProfessionalService _professionals;
    private readonly ClientService _clients;
    private readonly CommissionsExportService _exports;

    private readonly Dictionary<Guid, string> _proNames = new();
    private readonly Dictionary<Guid, string> _clientNames = new();

    private List<ReportEntry> _loaded = new();

    public ObservableCollection<CommissionRow> Rows { get; } = new();
    public ObservableCollection<Option<Guid?>> ProfessionalFilterOptions { get; } = new();
    public ObservableCollection<CommissionTotalsTile> TotalsTiles { get; } = new();
    public ObservableCollection<Option<ReportRangePreset>> FilterOptions { get; } = new();

    [ObservableProperty] private Option<Guid?>? selectedProfessionalFilter;
    [ObservableProperty] private Option<ReportRangePreset>? selectedFilterOption;

    [ObservableProperty] private DateTimeOffset fromDate = DateTimeOffset.Now;
    [ObservableProperty] private DateTimeOffset toDate = DateTimeOffset.Now;

    [ObservableProperty] private string resultsTitle = "";
    [ObservableProperty] private string rangeLabel = "Rango";
    [ObservableProperty] private string rangeValue = "";

    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;

    private bool _isLoading;
    private bool _applyingPreset;

    // Local export debe ignorar filtro profesional, así que no puede depender de Rows (Rows está filtrado).
    public bool CanExportLocal => _loaded.Any() && BuildRowsForExport(ignoreProfessionalFilter: true).Count > 0;

    // Profesional export depende de selección y que haya filas para ese profesional (según rango actual).
    public bool CanExportProfessional =>
        SelectedProfessionalFilter?.Value is Guid proId &&
        BuildRowsForExport(ignoreProfessionalFilter: false).Any(r => r.ProfessionalId == proId);

    public CommissionsViewModel(
        ReportService reports,
        ProfessionalService professionals,
        ClientService clients,
        CommissionsExportService exports)
    {
        _reports = reports;
        _professionals = professionals;
        _clients = clients;
        _exports = exports;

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
            IsBusy = true;

            await LoadNameDictionariesAsync();
            await LoadProfessionalFilterOptionsAsync();
            await LoadRowsAsync();

            OnPropertyChanged(nameof(CanExportLocal));
            OnPropertyChanged(nameof(CanExportProfessional));
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
            _isLoading = false;
        }
    }

    [RelayCommand]
    public Task RefreshAsync() => LoadAsync();

    partial void OnSelectedProfessionalFilterChanged(Option<Guid?>? value)
    {
        ApplyFiltersToRowsAndTotals();
        OnPropertyChanged(nameof(CanExportLocal));
        OnPropertyChanged(nameof(CanExportProfessional));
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
            _proNames[p.Id] = string.IsNullOrWhiteSpace(p.FullName)
                ? $"{p.FirstName} {p.LastName1}".Trim()
                : p.FullName;

        var clients = await _clients.GetAllAsync();
        foreach (var c in clients)
            _clientNames[c.Id] = string.IsNullOrWhiteSpace(c.FullName)
                ? $"{c.FirstName} {c.LastName1}".Trim()
                : c.FullName;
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
        ResultsTitle = $"Comisiones: {from:yyyy-MM-dd} → {to:yyyy-MM-dd}";

        ApplyFiltersToRowsAndTotals();
    }

    private void ApplyFiltersToRowsAndTotals()
    {
        // Rows SI respeta el filtro (para la vista).
        var from = DateOnly.FromDateTime(FromDate.DateTime.Date);
        var to = DateOnly.FromDateTime(ToDate.DateTime.Date);
        var proId = SelectedProfessionalFilter?.Value;

        var filteredEntries = _loaded.Where(x =>
            x.ServiceDate >= from &&
            x.ServiceDate <= to &&
            (proId is null || x.ProfessionalId == proId.Value)).ToList();

        Rows.Clear();

        var culture = CultureInfo.GetCultureInfo("es-CO");

        foreach (var entry in filteredEntries.OrderByDescending(x => x.ServiceDate).ThenBy(x => x.StartTime))
        {
            var proName = _proNames.TryGetValue(entry.ProfessionalId, out var pn) ? pn : "—";
            var clientName = _clientNames.TryGetValue(entry.ClientId, out var cn) ? cn : "—";

            if ((entry.Services is null || entry.Services.Count == 0) || (entry.Products is null || entry.Products.Count == 0))
                continue;

            foreach (var s in entry.Services)
            {
                var ratePct = s.CommissionRateSnapshot * 100m;

                Rows.Add(new CommissionRow
                {
                    Date = entry.ServiceDate.ToDateTime(TimeOnly.MinValue),
                    DateText = entry.ServiceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    StartTime = entry.StartTime.ToString("h:mm tt", culture),
                    EndTime = entry.EndTime.ToString("h:mm tt", culture),

                    ProfessionalId = entry.ProfessionalId,
                    Professional = proName,

                    ClientId = entry.ClientId,
                    Client = clientName,

                    ServiceName = s.ServiceNameSnapshot ?? "",

                    Price = s.PriceSnapshot,
                    PriceText = s.PriceSnapshot.ToString("C0", culture),

                    CommissionRate = s.CommissionRateSnapshot,
                    CommissionRateText = $"{ratePct:0.##}%",

                    ProfessionalShare = s.ProfessionalShareSnapshot,
                    ProfessionalShareText = s.ProfessionalShareSnapshot.ToString("C0", culture),

                    LocalShare = s.LocalShareSnapshot,
                    LocalShareText = s.LocalShareSnapshot.ToString("C0", culture),
                });
            }

            foreach (var p in entry.Products)
            {
                Rows.Add(new CommissionRow
                {
                    Date = entry.ServiceDate.ToDateTime(TimeOnly.MinValue),
                    DateText = entry.ServiceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    StartTime = entry.StartTime.ToString("h:mm tt", culture),
                    EndTime = entry.EndTime.ToString("h:mm tt", culture),

                    ProfessionalId = entry.ProfessionalId,
                    Professional = proName,

                    ClientId = entry.ClientId,
                    Client = clientName,

                    ServiceName = $"[Producto] {p.ProductNameSnapshot}",

                    Price = p.TotalValue,
                    PriceText = p.TotalValue.ToString("C0", culture),

                    CommissionRate = 0,
                    CommissionRateText = "0%",

                    ProfessionalShare = 0,
                    ProfessionalShareText = "$ 0",

                    LocalShare = p.TotalValue,
                    LocalShareText = p.TotalValue.ToString("C0", culture),
                });
            }
        }

        RebuildTotalsFromRows(Rows.ToList());

        OnPropertyChanged(nameof(CanExportLocal));
        OnPropertyChanged(nameof(CanExportProfessional));
    }

    private void RebuildTotalsFromRows(IReadOnlyList<CommissionRow> rows)
    {
        TotalsTiles.Clear();

        var culture = CultureInfo.GetCultureInfo("es-CO");

        var gross = rows.Sum(x => x.Price);
        var pro = rows.Sum(x => x.ProfessionalShare);
        var local = rows.Sum(x => x.LocalShare);

        TotalsTiles.Add(new CommissionTotalsTile { Title = "Bruto", Value = gross.ToString("C0", culture) });
        TotalsTiles.Add(new CommissionTotalsTile { Title = "Comisión", Value = pro.ToString("C0", culture) });
        TotalsTiles.Add(new CommissionTotalsTile { Title = "Local", Value = local.ToString("C0", culture) });
    }

    private (DateOnly from, DateOnly to) CurrentRange()
    {
        var from = DateOnly.FromDateTime(FromDate.DateTime.Date);
        var to = DateOnly.FromDateTime(ToDate.DateTime.Date);
        return (from, to);
    }

    // --- EXPORT HELPERS ---
    // ignoreProfessionalFilter = true -> Local (todo el local)
    // ignoreProfessionalFilter = false -> respeta filtro (para profesional / lo que ves)
    private List<CommissionRow> BuildRowsForExport(bool ignoreProfessionalFilter)
    {
        var from = DateOnly.FromDateTime(FromDate.DateTime.Date);
        var to = DateOnly.FromDateTime(ToDate.DateTime.Date);

        Guid? proId = ignoreProfessionalFilter ? null : SelectedProfessionalFilter?.Value;

        var filteredEntries = _loaded.Where(x =>
            x.ServiceDate >= from &&
            x.ServiceDate <= to &&
            (proId is null || x.ProfessionalId == proId.Value)).ToList();

        var culture = CultureInfo.GetCultureInfo("es-CO");
        var rows = new List<CommissionRow>();

        foreach (var entry in filteredEntries.OrderByDescending(x => x.ServiceDate).ThenBy(x => x.StartTime))
        {
            var proName = _proNames.TryGetValue(entry.ProfessionalId, out var pn) ? pn : "—";
            var clientName = _clientNames.TryGetValue(entry.ClientId, out var cn) ? cn : "—";

            if ((entry.Services is null || entry.Services.Count == 0) || (entry.Products is null || entry.Products.Count == 0))
                continue;

            foreach (var s in entry.Services)
            {
                var ratePct = s.CommissionRateSnapshot * 100m;

                rows.Add(new CommissionRow
                {
                    Date = entry.ServiceDate.ToDateTime(TimeOnly.MinValue),
                    DateText = entry.ServiceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    StartTime = entry.StartTime.ToString("h:mm tt", culture),
                    EndTime = entry.EndTime.ToString("h:mm tt", culture),

                    ProfessionalId = entry.ProfessionalId,
                    Professional = proName,

                    ClientId = entry.ClientId,
                    Client = clientName,

                    ServiceName = s.ServiceNameSnapshot ?? "",

                    Price = s.PriceSnapshot,
                    PriceText = s.PriceSnapshot.ToString("C0", culture),

                    CommissionRate = s.CommissionRateSnapshot,
                    CommissionRateText = $"{ratePct:0.##}%",

                    ProfessionalShare = s.ProfessionalShareSnapshot,
                    ProfessionalShareText = s.ProfessionalShareSnapshot.ToString("C0", culture),

                    LocalShare = s.LocalShareSnapshot,
                    LocalShareText = s.LocalShareSnapshot.ToString("C0", culture),
                });
            }

            foreach (var p in entry.Products)
            {
                rows.Add(new CommissionRow
                {
                    Date = entry.ServiceDate.ToDateTime(TimeOnly.MinValue),
                    DateText = entry.ServiceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    StartTime = entry.StartTime.ToString("h:mm tt", culture),
                    EndTime = entry.EndTime.ToString("h:mm tt", culture),

                    ProfessionalId = entry.ProfessionalId,
                    Professional = proName,

                    ClientId = entry.ClientId,
                    Client = clientName,

                    ServiceName = $"[Producto] {p.ProductNameSnapshot}",

                    Price = p.TotalValue,
                    PriceText = p.TotalValue.ToString("C0", culture),

                    CommissionRate = 0,
                    CommissionRateText = "0%",

                    ProfessionalShare = 0,
                    ProfessionalShareText = "$ 0",

                    LocalShare = p.TotalValue,
                    LocalShareText = p.TotalValue.ToString("C0", culture),
                });
            }
        }

        return rows;
    }

    // --- EXPORT COMMANDS ---
    [RelayCommand]
    public async Task ExportLocalPdfAsync()
    {
        ErrorMessage = null;

        try
        {
            var rows = BuildRowsForExport(ignoreProfessionalFilter: true);
            if (rows.Count == 0)
            {
                ErrorMessage = "No hay datos para exportar (Local).";
                return;
            }

            var (from, to) = CurrentRange();
            await _exports.ExportLocalPdfAsync(
                rows: rows,
                from: from,
                to: to,
                ct: CancellationToken.None);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            OnPropertyChanged(nameof(CanExportLocal));
            OnPropertyChanged(nameof(CanExportProfessional));
        }
    }

    [RelayCommand]
    public async Task ExportLocalExcelAsync()
    {
        ErrorMessage = null;

        try
        {
            var rows = BuildRowsForExport(ignoreProfessionalFilter: true);
            if (rows.Count == 0)
            {
                ErrorMessage = "No hay datos para exportar (Local).";
                return;
            }

            var (from, to) = CurrentRange();
            await _exports.ExportLocalExcelAsync(
                rows: rows,
                from: from,
                to: to,
                ct: CancellationToken.None);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            OnPropertyChanged(nameof(CanExportLocal));
            OnPropertyChanged(nameof(CanExportProfessional));
        }
    }

    [RelayCommand]
    public async Task ExportProfessionalPdfAsync()
    {
        ErrorMessage = null;

        try
        {
            if (SelectedProfessionalFilter?.Value is not Guid proId)
            {
                ErrorMessage = "Selecciona un profesional para exportar.";
                return;
            }

            var proName = SelectedProfessionalFilter.Display;

            var rows = BuildRowsForExport(ignoreProfessionalFilter: false)
                .Where(r => r.ProfessionalId == proId)
                .ToList();

            if (rows.Count == 0)
            {
                ErrorMessage = "No hay datos para exportar para ese profesional.";
                return;
            }

            var (from, to) = CurrentRange();
            await _exports.ExportProfessionalPdfAsync(
                rows: rows,
                professionalName: proName,
                from: from,
                to: to,
                ct: CancellationToken.None);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            OnPropertyChanged(nameof(CanExportLocal));
            OnPropertyChanged(nameof(CanExportProfessional));
        }
    }

    [RelayCommand]
    public async Task ExportProfessionalExcelAsync()
    {
        ErrorMessage = null;

        try
        {
            if (SelectedProfessionalFilter?.Value is not Guid proId)
            {
                ErrorMessage = "Selecciona un profesional para exportar.";
                return;
            }

            var proName = SelectedProfessionalFilter.Display;

            var rows = BuildRowsForExport(ignoreProfessionalFilter: false)
                .Where(r => r.ProfessionalId == proId)
                .ToList();

            if (rows.Count == 0)
            {
                ErrorMessage = "No hay datos para exportar para ese profesional.";
                return;
            }

            var (from, to) = CurrentRange();
            await _exports.ExportProfessionalExcelAsync(
                rows: rows,
                professionalName: proName,
                from: from,
                to: to,
                ct: CancellationToken.None);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            OnPropertyChanged(nameof(CanExportLocal));
            OnPropertyChanged(nameof(CanExportProfessional));
        }
    }
}