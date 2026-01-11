using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using MusaReport.Presentation.Views;
using Windows.Foundation;

namespace MusaReport.Presentation;

public sealed partial class MainWindow : Window
{
    private bool _dragging;
    private Point _lastPoint;

    private double _lastOpenWidth = 260;

    private const double MinPaneWidth = 200;
    private const double MaxPaneWidth = 420;

    public MainWindow()
    {
        InitializeComponent();

        // inicial
        LeftColumn.Width = new GridLength(_lastOpenWidth);
        Nav.OpenPaneLength = _lastOpenWidth;

        ContentFrame.Navigate(typeof(ProfessionalsPage));
    }

    private void Nav_PaneClosed(NavigationView sender, object args)
    {
        // al colapsar: la columna izquierda debe ser compacta (si no, queda el hueco)
        var compact = sender.CompactPaneLength;
        LeftColumn.Width = new GridLength(compact, GridUnitType.Pixel);

        // opcional: ocultar handle si está cerrado
        DragHandle.Opacity = 0;
        DragHandle.IsHitTestVisible = false;
    }

    private void Nav_PaneOpened(NavigationView sender, object args)
    {
        // al abrir: restaurar el ancho que el usuario dejó
        LeftColumn.Width = new GridLength(_lastOpenWidth, GridUnitType.Pixel);
        sender.OpenPaneLength = _lastOpenWidth;

        DragHandle.Opacity = 0.35;
        DragHandle.IsHitTestVisible = true;
    }

    private void DragHandle_PointerPressed(object sender, PointerRoutedEventArgs e)
    {
        // si está cerrado, no se arrastra
        if (!Nav.IsPaneOpen) return;

        _dragging = true;
        _lastPoint = e.GetCurrentPoint(RootGrid).Position;
        DragHandle.CapturePointer(e.Pointer);
        e.Handled = true;
    }

    private void DragHandle_PointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (!_dragging) return;

        var p = e.GetCurrentPoint(RootGrid).Position;
        var dx = p.X - _lastPoint.X;
        _lastPoint = p;

        var current = _lastOpenWidth;
        var next = current + dx;

        if (next < MinPaneWidth) next = MinPaneWidth;
        if (next > MaxPaneWidth) next = MaxPaneWidth;

        _lastOpenWidth = next;

        LeftColumn.Width = new GridLength(next, GridUnitType.Pixel);
        Nav.OpenPaneLength = next;

        e.Handled = true;
    }

    private void DragHandle_PointerReleased(object sender, PointerRoutedEventArgs e)
    {
        _dragging = false;
        DragHandle.ReleasePointerCapture(e.Pointer);
        e.Handled = true;
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem item) return;

        switch (item.Tag?.ToString())
        {
            case "professionals": ContentFrame.Navigate(typeof(ProfessionalsPage)); break;
            case "clients": ContentFrame.Navigate(typeof(ClientsPage)); break;
            case "services": ContentFrame.Navigate(typeof(ServicesPage)); break;
            case "reports": /* luego */ break;
            case "export": /* luego */ break;
        }
    }
}
