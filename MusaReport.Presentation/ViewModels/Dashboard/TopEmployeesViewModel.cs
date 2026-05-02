using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using SkiaSharp;
using LiveChartsCore.SkiaSharpView.Painting;
using MusaReport.Application.Services;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Globalization;

public partial class TopEmployeesViewModel : ObservableObject
{
    private readonly FinancialAnalyticsService _service;

    public ISeries[] Series { get; set; } = Array.Empty<ISeries>();
    public Axis[] YAxes { get; set; } = Array.Empty<Axis>();
    public Axis[] XAxes { get; set; } = Array.Empty<Axis>();

    public TopEmployeesViewModel(FinancialAnalyticsService service)
    {
        _service = service;
    }

    public async Task LoadAsync()
    {
        var from = DateTime.Now.AddMonths(-6);
        var to = DateTime.Now;
        var co = new CultureInfo("es-CO");

        var data = await _service.GetTopEmployees(from, to);

        Series = new ISeries[]
        {
            new RowSeries<decimal>
            {
                Values = data.Select(x => x.Total).ToArray(),
                Name = "Ingresos",
                Fill = new SolidColorPaint(SKColors.SeaGreen),
                MaxBarWidth = 35,
                DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Middle,
                DataLabelsFormatter = point => point.Coordinate.PrimaryValue.ToString("C0", co)
            }
        };

        var max = data.Any() ? data.Max(x => x.Total) : 0;

        XAxes = new Axis[]
        {
            new Axis
            {
                MinLimit = 0,
                MaxLimit = (double)max * 1.1, // 👈 deja un pequeño margen (10%)

                Labeler = value => value.ToString("C0", co),

                SeparatorsPaint = null // opcional (más limpio)
            }
        };

        YAxes = new Axis[]
        {
            new Axis
            {
                Labels = data.Select(x => x.Name).ToArray()
            }
        };

        OnPropertyChanged(nameof(Series));
        OnPropertyChanged(nameof(YAxes));
        OnPropertyChanged(nameof(XAxes));
    }
}