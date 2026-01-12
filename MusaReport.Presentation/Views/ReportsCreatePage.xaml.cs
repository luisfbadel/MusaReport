using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Domain.Entities;
using MusaReport.Presentation.ViewModels;
using System;
using System.Linq;

namespace MusaReport.Presentation.Views;

public sealed partial class ReportsCreatePage : Page
{
    public ReportsCreateViewModel ViewModel { get; }

    private bool _suppressNextOpen;

    public ReportsCreatePage()
    {
        InitializeComponent();
        ViewModel = App.Host.Services.GetRequiredService<ReportsCreateViewModel>();
        DataContext = ViewModel;
        Loaded += async (_, __) => await ViewModel.LoadAsync();
    }

    private void SuppressNextOpen() => _suppressNextOpen = true;

    private bool ShouldSuppressOpen()
    {
        if (!_suppressNextOpen) return false;
        _suppressNextOpen = false;
        return true;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!ViewModel.CanSave)
        {
            ViewModel.ErrorMessage = "Completa profesional, cliente y al menos un servicio.";
            return;
        }

        var dialog = new ContentDialog
        {
            XamlRoot = RootPage.XamlRoot,
            Title = "Confirmar registro",
            Content = "¿Estás seguro de guardar este registro?\n\nEste registro NO se podrá editar ni eliminar después.",
            PrimaryButtonText = "Guardar",
            CloseButtonText = "Cancelar",
            DefaultButton = ContentDialogButton.Primary
        };

        var result = await dialog.ShowAsync();
        if (result != ContentDialogResult.Primary)
            return;

        await ViewModel.SaveConfirmedAsync();
    }

    private void ProDrop_Click(object sender, RoutedEventArgs e)
    {
        if (ShouldSuppressOpen()) return;
        ProFlyout.ShowAt(ProDrop);
    }

    private void ProFlyout_Opening(object sender, object e)
    {
        ViewModel.ProfessionalSearch = "";
        ViewModel.ApplyProfessionalSuggestions("");
        ProSearchBox.Focus(FocusState.Programmatic);
    }

    private void ProSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        => ViewModel.ApplyProfessionalSuggestions(ProSearchBox.Text);

    private void ProList_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is not Professional p) return;

        ViewModel.SelectedProfessional = p;

        SuppressNextOpen();
        ProFlyout.Hide();
    }

    private void ClientDrop_Click(object sender, RoutedEventArgs e)
    {
        if (ShouldSuppressOpen()) return;
        ClientFlyout.ShowAt(ClientDrop);
    }

    private void ClientFlyout_Opening(object sender, object e)
    {
        ViewModel.ClientSearch = "";
        ViewModel.ApplyClientSuggestions("");
        ClientSearchBox.Focus(FocusState.Programmatic);
    }

    private void ClientSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        => ViewModel.ApplyClientSuggestions(ClientSearchBox.Text);

    private void ClientList_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is not Client c) return;

        ViewModel.SelectedClient = c;

        SuppressNextOpen();
        ClientFlyout.Hide();
    }

    private void ServiceDrop_Click(object sender, RoutedEventArgs e)
    {
        if (ShouldSuppressOpen()) return;
        ServiceFlyout.ShowAt(ServiceDrop);
    }

    private void ServiceFlyout_Opening(object sender, object e)
    {
        ViewModel.ServiceSearch = "";
        ViewModel.ApplyServiceSuggestions("");
        ServiceSearchBox.Focus(FocusState.Programmatic);
    }

    private void ServiceSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        => ViewModel.ApplyServiceSuggestions(ServiceSearchBox.Text);

    private void ServiceList_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is not ServiceCatalog s) return;

        if (!ViewModel.SelectedServices.Any(x => x.Id == s.Id))
            ViewModel.AddServiceCommand.Execute(s);

        SuppressNextOpen();
        ServiceFlyout.Hide();
    }
}
