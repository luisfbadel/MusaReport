using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Presentation.ViewModels;

namespace MusaReport.Presentation.Views;

public sealed partial class ClientsPage : Page
{
    public ClientsViewModel ViewModel { get; }

    public ClientsPage()
    {
        InitializeComponent();
        ViewModel = App.Host.Services.GetRequiredService<ClientsViewModel>();
        DataContext = ViewModel;
        Loaded += async (_, __) => await ViewModel.LoadAsync();
    }
}