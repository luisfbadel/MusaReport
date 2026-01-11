using Microsoft.UI.Xaml.Controls;

namespace MusaReport.Presentation.Views;

public sealed partial class ShellPage : Page
{
    public ShellPage()
    {
        InitializeComponent();

        // Default: Reportes
        Nav.SelectedItem = Nav.MenuItems[0];
        ContentFrame.Navigate(typeof(ReportsPage));
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItemContainer is not NavigationViewItem item)
            return;

        var tag = item.Tag?.ToString();

        switch (tag)
        {
            case "reports":
                ContentFrame.Navigate(typeof(ReportsPage));
                break;
            case "professionals":
                ContentFrame.Navigate(typeof(ProfessionalsPage));
                break;
            case "clients":
                ContentFrame.Navigate(typeof(ClientsPage));
                break;
            case "services":
                ContentFrame.Navigate(typeof(ServicesPage));
                break;
            case "export":
                ContentFrame.Navigate(typeof(ExportPage));
                break;
        }
    }
}
