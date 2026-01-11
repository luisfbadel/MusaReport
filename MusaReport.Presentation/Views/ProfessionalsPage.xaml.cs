using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Presentation.ViewModels;

namespace MusaReport.Presentation.Views;

public sealed partial class ProfessionalsPage : Page
{
    public ProfessionalsViewModel ViewModel { get; }

    public ProfessionalsPage()
    {
        InitializeComponent();
        ViewModel = App.Host.Services.GetRequiredService<ProfessionalsViewModel>();
        DataContext = ViewModel;
        Loaded += async (_, __) => await ViewModel.LoadAsync();
    }
}