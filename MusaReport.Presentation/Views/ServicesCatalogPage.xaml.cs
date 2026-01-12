using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Domain.Entities;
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

    private void ServicesList_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is not ServiceCatalog s) return;
        ViewModel.OpenDetailsCommand.Execute(s);
    }
}