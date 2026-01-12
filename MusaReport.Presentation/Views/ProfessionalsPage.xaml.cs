using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Domain.Entities;
using MusaReport.Presentation.ViewModels;
using System;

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

    private void ProfessionalsList_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is not Professional p) return;
        ViewModel.OpenDetailsCommand.Execute(p);
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        if (fe.DataContext is not Professional p) return;

        var dialog = new ContentDialog
        {
            Title = "Confirmar eliminación",
            Content =
                "¿Estás seguro de eliminar este profesional?\n\n" +
                "Esta acción NO se puede deshacer.",
            PrimaryButtonText = "Eliminar",
            CloseButtonText = "Cancelar",
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = XamlRoot
        };

        var result = await dialog.ShowAsync();
        if (result == ContentDialogResult.Primary)
        {
            if (ViewModel.DeleteItemCommand.CanExecute(p))
                ViewModel.DeleteItemCommand.Execute(p);
        }
    }
}
