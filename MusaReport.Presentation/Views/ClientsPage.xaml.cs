using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Domain.Entities;
using MusaReport.Presentation.ViewModels;
using System;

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

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        if (fe.DataContext is not Client c) return;

        var dialog = new ContentDialog
        {
            Title = "Confirmar eliminación",
            Content =
                "¿Estás seguro de eliminar este cliente?\n\n" +
                "Esta acción NO se puede deshacer.",
            PrimaryButtonText = "Eliminar",
            CloseButtonText = "Cancelar",
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = XamlRoot
        };

        var result = await dialog.ShowAsync();
        if (result == ContentDialogResult.Primary)
        {
            if (ViewModel.DeleteItemCommand.CanExecute(c))
                ViewModel.DeleteItemCommand.Execute(c);
        }
    }
}
