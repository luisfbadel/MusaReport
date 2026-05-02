using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using MusaReport.Application.Services;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.ApplicationModel.Chat;

namespace MusaReport.Presentation.ViewModels.Dashboard
{
    public class ChartItem
    {
        public string Label { get; set; } = "";
        public decimal Value { get; set; }
    }

    public partial class MonthlyIncomeViewModel : ObservableObject
    {
        private readonly FinancialAnalyticsService _service;

        public ObservableCollection<ChartItem> Items { get; set; } = new();
        public ISeries[] Series { get; set; } = Array.Empty<ISeries>();
        public Axis[] XAxes { get; set; } = Array.Empty<Axis>();
        public Axis[] YAxes { get; set; } = Array.Empty<Axis>();

        public MonthlyIncomeViewModel(FinancialAnalyticsService service)
        {
            _service = service;
        }

        public async Task LoadAsync()
        {
            var from = DateTime.Now.AddMonths(-6);
            var to = DateTime.Now;

            var data = await _service.GetMonthlyIncome(from, to);

            Items.Clear();

            foreach (var item in data)
            {
                Items.Add(new ChartItem
                {
                    Label = item.Month,
                    Value = item.Total
                });
            }

            Series = new ISeries[]
            {
                new ColumnSeries<decimal>
                {
                    Values = Items.Select(x => x.Value).ToArray(),
                    Name = "Ingresos",
                    Fill = new SolidColorPaint(SKColors.DodgerBlue),
                    MaxBarWidth = 60
                }
            };

            XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = Items.Select(x => x.Label).ToArray()
                }
            };

            var co = new CultureInfo("es-CO");

            YAxes = new Axis[]
            {
                new Axis
                {
                    Labeler = value => value.ToString("C0", co)
                }
            };

            OnPropertyChanged(nameof(Series));
            OnPropertyChanged(nameof(XAxes));
            OnPropertyChanged(nameof(YAxes));
        }
    }
}