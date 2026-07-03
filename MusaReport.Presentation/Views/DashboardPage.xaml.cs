using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MusaReport.Presentation.ViewModels.Dashboard;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

namespace MusaReport.Presentation.Views
{
    public sealed partial class DashboardPage : Page
    {
        public DashboardViewModel ViewModel { get; }

        public DashboardPage()
        {
            InitializeComponent();

            ViewModel = App.Host.Services.GetRequiredService<DashboardViewModel>();
            DataContext = ViewModel;

            Loaded += async (_, _) => await ViewModel.LoadAsync();
        }
    }
}