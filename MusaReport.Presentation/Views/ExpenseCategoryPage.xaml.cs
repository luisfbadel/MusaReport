using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MusaReport.Presentation.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MusaReport.Presentation.Views;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class ExpenseCategoryPage : Page
{
    public ExpenseCategoryViewModel ViewModel { get; }

    public ExpenseCategoryPage()
    {
        InitializeComponent();

        ViewModel = App.Host.Services.GetRequiredService<ExpenseCategoryViewModel>();
        DataContext = ViewModel;

        Loaded += async (_, _) => await ViewModel.LoadAsync();
    }
}
