using Microsoft.UI.Xaml;
using MusaReport.Presentation.Views;

namespace MusaReport.Presentation;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        RootFrame.Navigate(typeof(ShellPage));
    }
}