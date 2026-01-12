using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Domain.Entities;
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

    private void ClientsList_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is not Client c) return;
        ViewModel.OpenDetailsCommand.Execute(c);
    }
}