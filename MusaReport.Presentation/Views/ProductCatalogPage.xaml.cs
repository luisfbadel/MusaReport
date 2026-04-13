using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using MusaReport.Domain.Entities;
using MusaReport.Presentation.ViewModels;
using System;

namespace MusaReport.Presentation.Views;

public sealed partial class ProductsPage : Page
{
    public ProductCatalogViewModel ViewModel { get; }

    public ProductsPage()
    {
        InitializeComponent();
        ViewModel = App.Host.Services.GetRequiredService<ProductCatalogViewModel>();
        DataContext = ViewModel;
        Loaded += async (_, __) => await ViewModel.LoadAsync();
    }

    private void ProductsList_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is not ProductCatalog p) return;
        ViewModel.OpenDetailsCommand.Execute(p);
    }

    private async void OpenNewOwnerDialog_Click(object sender, RoutedEventArgs e)
    {
        var vm = DataContext as ProductCatalogViewModel;
        if (vm == null) return;

        var dialog = new ContentDialog
        {
            Title = "Nuevo proveedor",
            PrimaryButtonText = "Guardar",
            CloseButtonText = "Cancelar",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot 
        };

        dialog.DataContext = vm;

        var panel = new StackPanel { Spacing = 10 };

        var nameBox = new TextBox { Header = "Nombre" };
        nameBox.SetBinding(TextBox.TextProperty, new Binding
        {
            Path = new PropertyPath("NewOwnerName"),
            Mode = BindingMode.TwoWay
        });

        var phoneBox = new TextBox { Header = "Teléfono" };
        phoneBox.SetBinding(TextBox.TextProperty, new Binding
        {
            Path = new PropertyPath("NewOwnerPhone"),
            Mode = BindingMode.TwoWay
        });

        var emailBox = new TextBox { Header = "Email" };
        emailBox.SetBinding(TextBox.TextProperty, new Binding
        {
            Path = new PropertyPath("NewOwnerEmail"),
            Mode = BindingMode.TwoWay
        });

        /*var commissionBox = new TextBox { Header = "Comisión (%)" };
        commissionBox.SetBinding(TextBox.TextProperty, new Binding
        {
            Path = new PropertyPath("NewOwnerCommissionText"),
            Mode = BindingMode.TwoWay
        });*/

        panel.Children.Add(nameBox);
        panel.Children.Add(phoneBox);
        panel.Children.Add(emailBox);
        //panel.Children.Add(commissionBox);

        dialog.Content = panel;

        var result = await dialog.ShowAsync();

        if (result == ContentDialogResult.Primary)
        {
            await vm.CreateExternalOwnerAsync();
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        if (fe.DataContext is not ProductCatalog p) return;

        var dialog = new ContentDialog
        {
            Title = "Confirmar eliminación",
            Content =
                "¿Estás seguro de eliminar este producto?\n\n" +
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