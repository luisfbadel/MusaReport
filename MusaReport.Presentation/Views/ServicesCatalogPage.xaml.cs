using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Domain.Entities;
using MusaReport.Presentation.ViewModels;
using System;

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

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        if (fe.DataContext is not ServiceCatalog s) return;

        var dialog = new ContentDialog
        {
            Title = "Confirmar eliminación",
            Content =
                "¿Estás seguro de eliminar este servicio?\n\n" +
                "Esta acción NO se puede deshacer.",
            PrimaryButtonText = "Eliminar",
            CloseButtonText = "Cancelar",
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = XamlRoot
        };

        var result = await dialog.ShowAsync();
        if (result == ContentDialogResult.Primary)
        {
            if (ViewModel.DeleteItemCommand.CanExecute(s))
                ViewModel.DeleteItemCommand.Execute(s);
        }
    }
}
