using CommunityToolkit.Mvvm.ComponentModel;
using MusaReport.Application.Services;
using System.Threading.Tasks;

public partial class GrowthViewModel : ObservableObject
{
    private readonly FinancialAnalyticsService _service;

    public GrowthViewModel(FinancialAnalyticsService service)
    {
        _service = service;
    }

    [ObservableProperty] private decimal growth;
    [ObservableProperty] private string growthText = "";
    [ObservableProperty] private string growthColor = "Gray";

    public async Task LoadAsync()
    {
        Growth = await _service.GetMonthlyGrowth();

        if (Growth == 0)
        {
            GrowthText = "Sin Datos para Comparar";
            GrowthColor = "Gray";
        }
        else
        {
            GrowthText = $"{Growth:+0.0;-0.0;0}%";

            GrowthColor = Growth > 0
                ? "Green"
                : "Red";
        }

        GrowthColor = Growth > 0
            ? "Green"
            : Growth < 0
                ? "Red"
                : "Gray";
    }
}