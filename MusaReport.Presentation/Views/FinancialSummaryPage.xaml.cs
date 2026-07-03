using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Presentation.ViewModels;


// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MusaReport.Presentation.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class FinancialSummaryPage : Page
    {
        public FinancialSummaryViewModel ViewModel { get; }

        public FinancialSummaryPage()
        {
            InitializeComponent();

            ViewModel = App.Host.Services.GetRequiredService<FinancialSummaryViewModel>();
            DataContext = ViewModel;

            Loaded += async (_, _) =>
            {
                await ViewModel.Load();
            };
        }
    }
}
