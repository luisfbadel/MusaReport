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
        _nav.SetNavigator(NavigateByTag);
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
        foreach (var mi in Nav.MenuItems)
        {
            if (mi is NavigationViewItem nvi && (nvi.Tag?.ToString() == tag))
            {
                Nav.SelectedItem = nvi;
                break;
            }
        }

        switch (tag)
        {
            case "reports_create":
                ContentFrame.Navigate(typeof(ReportsCreatePage));
                break;

            case "reports_list":
                ContentFrame.Navigate(typeof(ReportListPage));
                break;

            case "commissions":
                ContentFrame.Navigate(typeof(CommissionsPage));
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

            case "products":
                ContentFrame.Navigate(typeof(ProductsPage));
                break;

            case "categories":
                ContentFrame.Navigate(typeof(ExpenseCategoryPage));
                break;

            case "expenses":
                ContentFrame.Navigate(typeof(ExpensesPage));
                break;

            case "financialSummary":
                ContentFrame.Navigate(typeof(FinancialSummaryPage));
                break;

            case "dashboard":
                ContentFrame.Navigate(typeof(DashboardPage));
                break;
            case "externalOwners":
                ContentFrame.Navigate(typeof(ExternalOwnerPage));
                break;
        }
    }
}