using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Presentation.Services;

namespace MusaReport.Presentation.Views;

public sealed partial class ShellPage : Page
{
    private readonly INavigationService _nav;

    public ShellPage()
    {
        InitializeComponent();

        _nav = App.Host.Services.GetRequiredService<INavigationService>();

        // Conecta el navigator
        _nav.SetNavigator(NavigateByTag);

        // Default: Crear registro
        NavigateByTag("reports_create");
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItemContainer is not NavigationViewItem item)
            return;

        NavigateByTag(item.Tag?.ToString() ?? "");
    }

    private void NavigateByTag(string tag)
    {
        // marcar el item en el menú (solo si existe)
        foreach (var mi in Nav.MenuItems)
        {
            if (mi is NavigationViewItem nvi && (nvi.Tag?.ToString() == tag))
            {
                Nav.SelectedItem = nvi;
                break;
            }
        }

        // navegar
        switch (tag)
        {
            case "reports_create":
                ContentFrame.Navigate(typeof(ReportsCreatePage));
                break;

            case "reports_list":
                ContentFrame.Navigate(typeof(ReportListPage));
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
