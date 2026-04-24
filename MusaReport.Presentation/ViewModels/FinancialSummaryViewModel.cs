using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Application.Services;
using MusaReport.Domain.Entities;
using MusaReport.Domain.Enums;
using MusaReport.Presentation.Models;
using MusaReport.Presentation.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace MusaReport.Presentation.ViewModels
{
    public partial class FinancialSummaryViewModel : ObservableObject
    {
        private readonly FinancialSummaryService _service;
  
        private readonly CultureInfo _co = new CultureInfo("es-CO");

        public string TotalIncomeFormatted => TotalIncome.ToString("C0", _co);
        public string TotalCostFormatted => TotalCost.ToString("C0", _co);
        public string TotalExpenseFormatted => TotalExpense.ToString("C0", _co);
        public string NetProfitFormatted => NetProfit.ToString("C0", _co);

        public string NetProfitColor => NetProfit >= 0 ? "Green" : "Red";

        public FinancialSummaryViewModel(FinancialSummaryService service)
        {
            _service = service;
            FromDate = DateTimeOffset.Now.AddDays(-30);
            ToDate = DateTimeOffset.Now;

            OnPropertyChanged(nameof(FromDate));
            OnPropertyChanged(nameof(ToDate));
        }

        [ObservableProperty] private DateTimeOffset fromDate;
        [ObservableProperty] private DateTimeOffset toDate;

        [ObservableProperty] private decimal totalIncome;
        [ObservableProperty] private decimal totalCost;
        [ObservableProperty] private decimal totalExpense;
        public decimal NetProfit => TotalIncome - TotalCost - TotalExpense;

        partial void OnTotalIncomeChanged(decimal value)
        {
            OnPropertyChanged(nameof(NetProfit));
            OnPropertyChanged(nameof(TotalIncomeFormatted));
            OnPropertyChanged(nameof(NetProfitFormatted));
        }

        partial void OnTotalCostChanged(decimal value)
        {
            OnPropertyChanged(nameof(NetProfit));
            OnPropertyChanged(nameof(TotalCostFormatted));
            OnPropertyChanged(nameof(NetProfitFormatted));
        }

        partial void OnTotalExpenseChanged(decimal value)
        {
            OnPropertyChanged(nameof(NetProfit));
            OnPropertyChanged(nameof(TotalExpenseFormatted));
            OnPropertyChanged(nameof(NetProfitFormatted));
            OnPropertyChanged(nameof(NetProfitColor));
        }

        [RelayCommand]
        public async Task ExportExcel()
        {
            var from = FromDate.DateTime.Date;
            var to = ToDate.DateTime.Date.AddDays(1);

            var data = await _service.GetMovementsForExport(from, to);

            var rows = data.Select(x => new FinancialMovementExportRow
            {
                Date = x.Date.ToString("dd/MM/yyyy"),
                Type = x.Type,
                Category = x.Category,
                Origin = x.Origin,
                Value = x.Value,
                Observation = x.Observation,
                Detail = x.Detail
            }).ToList();

            var picker = new FileSavePicker();

            var hwnd = WindowNative.GetWindowHandle(App.MainWindow);
            InitializeWithWindow.Initialize(picker, hwnd);

            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
            picker.FileTypeChoices.Add("Excel", new List<string>() { ".xlsx" });
            picker.SuggestedFileName = $"PyG_{DateTime.Now:yyyyMMddHHmmss}";

            var file = await picker.PickSaveFileAsync();

            if (file == null)
                return;

            // Guardar con ClosedXML
            ReportExcelExporter.ExportFinancialMovements(
                file.Path,
                rows,
                "Estado de Resultados",
                $"{from:dd/MM/yyyy} - {to:dd/MM/yyyy}"
            );

            var dialog = new ContentDialog
            {
                Title = "Exportación exitosa",
                Content = $"Archivo guardado en:\n{file.Path}",
                CloseButtonText = "OK",
                XamlRoot = App.MainWindow.Content.XamlRoot
            };

            await dialog.ShowAsync();
        }

        [RelayCommand]
        public async Task Load()
        {
            System.Diagnostics.Debug.WriteLine("Consultando...");

            var from = FromDate.DateTime.Date;
            var to = ToDate.DateTime.Date.AddDays(1);

            System.Diagnostics.Debug.WriteLine($"FROM: {from}");
            System.Diagnostics.Debug.WriteLine($"TO: {to}");

            var result = await _service.GetSummary(from, to);

            TotalIncome = result.TotalIncome;
            TotalCost = result.TotalCost;
            TotalExpense = result.TotalExpense;

        }


    }
}
