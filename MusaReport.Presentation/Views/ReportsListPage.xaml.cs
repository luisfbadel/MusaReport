using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Presentation.ViewModels;

namespace MusaReport.Presentation.Views;

public sealed partial class ReportListPage : Page
{
    public ReportListViewModel ViewModel { get; }

    public ReportListPage()
    {
        InitializeComponent();
        ViewModel = App.Host.Services.GetRequiredService<ReportListViewModel>();
        DataContext = ViewModel;

        Loaded += async (_, __) => await ViewModel.LoadAsync();
    }
}
