using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusaReport.Application.Services;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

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
