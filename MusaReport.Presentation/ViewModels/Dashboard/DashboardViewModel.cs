using CommunityToolkit.Mvvm.ComponentModel;
using MusaReport.Application.Services;
using System.Threading.Tasks;

namespace MusaReport.Presentation.ViewModels.Dashboard
{
    public partial class DashboardViewModel : ObservableObject
    {
        public MonthlyIncomeViewModel MonthlyIncome { get; }
        public TopEmployeesViewModel TopEmployees { get; }
        public GrowthViewModel Growth { get; }

        private readonly FinancialAnalyticsService _analytics;

        [ObservableProperty] private string currentMonthIncomeText = "$ 0";
        [ObservableProperty] private string topEmployeeName = "--";
        [ObservableProperty] private string topEmployeeAmountText = "";
        [ObservableProperty] private string topClientName = "--";
        [ObservableProperty] private string topClientAmountText = "";

        public DashboardViewModel(
            MonthlyIncomeViewModel monthlyIncome,
            TopEmployeesViewModel topEmployees,
            GrowthViewModel growth,
            FinancialAnalyticsService analytics)
        {
            MonthlyIncome = monthlyIncome;
            TopEmployees = topEmployees;
            Growth = growth;
            _analytics = analytics;
        }

        public async Task LoadAsync()
        {
            await MonthlyIncome.LoadAsync();
            await TopEmployees.LoadAsync();
            await Growth.LoadAsync();

            var co = new System.Globalization.CultureInfo("es-CO");

            // KPI 1: Ingresos del mes
            var income = await _analytics.GetCurrentMonthIncome();
            CurrentMonthIncomeText = income.ToString("C0", co);

            // KPI 2: Top empleado
            var top = await _analytics.GetTopEmployeeCurrentMonth();

            if (top is null)
            {
                TopEmployeeName = "N/A";
                TopEmployeeAmountText = "";
            }
            else
            {
                TopEmployeeName = top.Value.Name;
                TopEmployeeAmountText = top.Value.Total.ToString("C0", co);
            }

            // KPI 3: Top cliente
            var topClient = await _analytics.GetTopClientCurrentMonth();

            if (topClient is null)
            {
                TopClientName = "N/A";
                TopClientAmountText = "";
            }
            else
            {
                TopClientName = topClient.Value.Name;
                TopClientAmountText = topClient.Value.Total.ToString("C0", co);
            }
        }
    }
}