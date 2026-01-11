using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Presentation.ViewModels;

namespace MusaReport.Presentation.Views;

public sealed partial class ServicesPage : Page
{
    public ServicesViewModel ViewModel { get; }

    public ServicesPage()
    {
        InitializeComponent();
        ViewModel = App.Host.Services.GetRequiredService<ServicesViewModel>();
        DataContext = ViewModel;
        Loaded += async (_, __) => await ViewModel.LoadAsync();
    }
}