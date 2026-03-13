using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Presentation.ViewModels;

namespace MusaReport.Presentation.Views;

public sealed partial class CommissionsPage : Page
{
    public CommissionsViewModel ViewModel { get; }

    public CommissionsPage()
    {
        InitializeComponent();
        ViewModel = App.Host.Services.GetRequiredService<CommissionsViewModel>();
        DataContext = ViewModel;
        Loaded += async (_, __) => await ViewModel.LoadAsync();
    }
}