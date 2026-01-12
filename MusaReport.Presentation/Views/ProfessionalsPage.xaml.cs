using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Domain.Entities;
using MusaReport.Presentation.ViewModels;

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
}