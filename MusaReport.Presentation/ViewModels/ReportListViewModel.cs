using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.UI.Xaml;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Presentation.Common;
using MusaReport.Presentation.Models;
using MusaReport.Presentation.Services;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Pickers;


namespace MusaReport.Presentation.ViewModels;

public partial class ReportListViewModel : ObservableObject
{
    private readonly ReportService _reports;
    private readonly ProfessionalService _professionals;
    private readonly ClientService _clients;

    private readonly Dictionary<Guid, string> _proNames = new();
    private readonly Dictionary<Guid, string> _clientNames = new();

    private List<ReportEntry> _loaded = new();
    private CancellationTokenSource? _cts;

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

    [ObservableProperty] private bool isBusy;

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
        QuestPDF.Settings.License = LicenseType.Community;
        BuildFilterOptions();
        SelectedFilterOption = FilterOptions.FirstOrDefault();
        ApplyPresetDates(SelectedFilterOption?.Value ?? ReportRangePreset.Today);
    }

    [RelayCommand]
    /*public async Task LoadAsync()
    {
        if (_isLoading) return;

        _isLoading = true;

        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        try
        {
            ErrorMessage = null;

            await LoadNameDictionariesAsync();
            await LoadProfessionalFilterOptionsAsync();

            var from = DateOnly.FromDateTime(FromDate.DateTime.Date);
            var to = DateOnly.FromDateTime(ToDate.DateTime.Date);

            var data = await _reports.GetByDateRangeAsync(from, to, ct);

            if (ct.IsCancellationRequested) return;

            _loaded = data.ToList();

            ResultsTitle = $"Registros: {from:yyyy-MM-dd} → {to:yyyy-MM-dd}";

            ApplyFiltersToRowsAndTotals();
        }
        catch (OperationCanceledException)
        {
            // normal
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            _isLoading = false;
        }
    }*/
    public async Task LoadAsync()
    {
        if (!await _loadLock.WaitAsync(0))
            return; // ← evita ejecuciones paralelas

        try
        {
            ErrorMessage = null;

            await LoadNameDictionariesAsync();
            await LoadProfessionalFilterOptionsAsync();

            var from = DateOnly.FromDateTime(FromDate.DateTime.Date);
            var to = DateOnly.FromDateTime(ToDate.DateTime.Date);

            var data = await _reports.GetByDateRangeAsync(from, to);

            _loaded = data.ToList();

            ResultsTitle = $"Registros: {from:yyyy-MM-dd} → {to:yyyy-MM-dd}";

            ApplyFiltersToRowsAndTotals();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            _loadLock.Release();
        }
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        await LoadAsync();
    }

    private readonly SemaphoreSlim _loadLock = new(1, 1);

    [RelayCommand]
    private async Task ExportExcelAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            ErrorMessage = null;

            if (Rows.Count == 0)
            {
                ErrorMessage = "No hay registros para exportar.";
                return;
            }

            var file = await PickSaveFileAsync(
                fileKindLabel: "Excel",
                defaultExtension: ".xlsx",
                baseFileName: "MusaReport_Registros",
                extensions: new[] { ".xlsx" });

            if (file is null) return;

            var professionalText = SelectedProfessionalFilter?.Display ?? "Todos";

            ReportExcelExporter.Export(
                filePath: file.Path,
                rows: Rows.ToList(),
                totals: TotalsTiles.ToList(),
                title: ResultsTitle,
                rangeText: RangeValue,
                professionalText: professionalText);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ExportPdfAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            ErrorMessage = null;

            if (Rows.Count == 0)
            {
                ErrorMessage = "No hay registros para exportar.";
                return;
            }

            var file = await PickSaveFileAsync(
                fileKindLabel: "PDF",
                defaultExtension: ".pdf",
                baseFileName: "MusaReport_Registros",
                extensions: new[] { ".pdf" });

            if (file is null) return;

            var professionalText = SelectedProfessionalFilter?.Display ?? "Todos";

            ReportPdfExporter.Export(
                filePath: file.Path,
                rows: Rows.ToList(),
                totals: TotalsTiles.ToList(),
                title: ResultsTitle,
                rangeText: RangeValue,
                professionalText: professionalText);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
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
        _ = RefreshAsync();
    }

    partial void OnFromDateChanged(DateTimeOffset value)
    {
        if (_applyingPreset) return;

        SelectedFilterOption = FilterOptions.FirstOrDefault(x => x.Value == ReportRangePreset.Custom);
        UpdateRangeText();
        //_ = RefreshAsync();
    }

    partial void OnToDateChanged(DateTimeOffset value)
    {
        if (_applyingPreset) return;

        SelectedFilterOption = FilterOptions.FirstOrDefault(x => x.Value == ReportRangePreset.Custom);
        UpdateRangeText();
        //_ = RefreshAsync();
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

    private void ApplyFiltersToRowsAndTotals()
    {
        var from = DateOnly.FromDateTime(FromDate.DateTime.Date);
        var to = DateOnly.FromDateTime(ToDate.DateTime.Date);
        var proId = SelectedProfessionalFilter?.Value;

        var filtered = _loaded.Where(x =>
            x.ServiceDate >= from &&
            x.ServiceDate <= to &&
            (proId is null || x.ProfessionalId == proId.Value)).ToList();

        var culture = CultureInfo.GetCultureInfo("es-CO");

        var newRows = new List<ReportListRow>();

        foreach (var entry in filtered
            .OrderByDescending(x => x.ServiceDate)
            .ThenBy(x => x.StartTime))
        {
            var proName = _proNames.TryGetValue(entry.ProfessionalId, out var pn) ? pn : "—";
            var clientName = _clientNames.TryGetValue(entry.ClientId, out var cn) ? cn : "—";

            var services = entry.Services ?? Enumerable.Empty<ReportEntryServiceCatalog>();
            var products = entry.Products ?? Enumerable.Empty<ReportEntryProductCatalog>();

            var servicesText = !services.Any()
                ? "Sin servicios"
                : string.Join(", ", services.Select(s => s.ServiceNameSnapshot));

            var productsText = !products.Any()
                ? "Sin productos"
                : string.Join(", ", products.Select(p => $"{p.ProductNameSnapshot} x{p.Quantity}"));

            var duration = TimeSpan.FromMinutes(entry.TotalDurationMinutes);

            newRows.Add(new ReportListRow
            {
                Date = entry.ServiceDate.ToDateTime(TimeOnly.MinValue),
                DateText = entry.ServiceDate.ToString("yyyy-MM-dd"),
                Professional = proName,
                Client = clientName,
                Services = servicesText,
                Products = productsText,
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

        // 🔥 ESTE ES EL FIX
        App.MainWindow.DispatcherQueue.TryEnqueue(() =>
        {
            Rows.Clear();

            foreach (var row in newRows)
            {
                Rows.Add(row);
            }

            RebuildTotalsFromEntries(filtered);
        });
    }
    /*  private void ApplyFiltersToRowsAndTotals()
      {
          var from = DateOnly.FromDateTime(FromDate.DateTime.Date);
          var to = DateOnly.FromDateTime(ToDate.DateTime.Date);
          var proId = SelectedProfessionalFilter?.Value;

          var filtered = _loaded.Where(x =>
              x.ServiceDate >= from &&
              x.ServiceDate <= to &&
              (proId is null || x.ProfessionalId == proId.Value)).ToList();

          var culture = CultureInfo.GetCultureInfo("es-CO");

          var newRows = new List<ReportListRow>();

          foreach (var entry in filtered
              .OrderByDescending(x => x.ServiceDate)
              .ThenBy(x => x.StartTime))
          {
              var proName = _proNames.TryGetValue(entry.ProfessionalId, out var pn) ? pn : "—";
              var clientName = _clientNames.TryGetValue(entry.ClientId, out var cn) ? cn : "—";

              var services = entry.Services ?? Enumerable.Empty<ReportEntryServiceCatalog>();
              var products = entry.Products ?? Enumerable.Empty<ReportEntryProductCatalog>();

              var servicesText = !services.Any()
                  ? "Sin servicios"
                  : string.Join(", ", services.Select(s => s.ServiceNameSnapshot));

              var productsText = !products.Any()
                  ? "Sin productos"
                  : string.Join(", ", products.Select(p => $"{p.ProductNameSnapshot} x{p.Quantity}"));

              var duration = TimeSpan.FromMinutes(entry.TotalDurationMinutes);

              newRows.Add(new ReportListRow
              {
                  Date = entry.ServiceDate.ToDateTime(TimeOnly.MinValue),
                  DateText = entry.ServiceDate.ToString("yyyy-MM-dd"),
                  Professional = proName,
                  Client = clientName,
                  Services = servicesText,
                  Products = productsText,
                  StartTime = entry.StartTime.ToString("h:mm tt", CultureInfo.GetCultureInfo("es-CO")),
                  EndTime = entry.EndTime.ToString("h:mm tt", CultureInfo.GetCultureInfo("es-CO")),
                  Duration = FormatDuration(duration),
                  TotalValue = entry.TotalValue.ToString("C0"),
                  PaymentMethod = entry.PaymentMethod.ToSpanish(),
                  BookingSource = entry.BookingSource.ToSpanish(),
                  ProfessionalId = entry.ProfessionalId,
                  ClientId = entry.ClientId,
                  PaymentMethodEnum = entry.PaymentMethod,
                  TotalValueDecimal = entry.TotalValue
              });
          }

          Rows.Clear();

          foreach (var row in newRows)
          {
              Rows.Add(row);
          }

          RebuildTotalsFromEntries(filtered);
      }*/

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

    private static async Task<StorageFile?> PickSaveFileAsync(
        string fileKindLabel,
        string defaultExtension,
        string baseFileName,
        string[] extensions)
    {
        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = $"{baseFileName}_{DateTime.Now:yyyyMMdd_HHmm}",
            DefaultFileExtension = defaultExtension
        };

        picker.FileTypeChoices.Add(fileKindLabel, extensions);
        Window window = App.MainWindow;
        PickerHelper.InitializePickerWithWindow(picker, window);

        return await picker.PickSaveFileAsync();
    }
}

public enum ReportRangePreset
{
    Today = 0,
    ThisWeek = 1,
    ThisMonth = 2,
    Custom = 3
}