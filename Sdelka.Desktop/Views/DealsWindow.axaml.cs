using Avalonia.Controls;
using Avalonia.Interactivity;
using Sdelka.Desktop.ViewModels;

namespace Sdelka.Desktop.Views;

public partial class DealsWindow : Window
{
    public DealsWindow()
    {
        InitializeComponent();
    }

    private void OnShipClick(object? sender, RoutedEventArgs e)
    {
        DealsViewModel? vm = this.DataContext as DealsViewModel;
        if (vm != null)
        {
            vm.ShipSelected();
        }
    }

    private void OnDeliverClick(object? sender, RoutedEventArgs e)
    {
        DealsViewModel? vm = this.DataContext as DealsViewModel;
        if (vm != null)
        {
            vm.DeliverSelected();
        }
    }

    private void OnConfirmClick(object? sender, RoutedEventArgs e)
    {
        DealsViewModel? vm = this.DataContext as DealsViewModel;
        if (vm != null)
        {
            vm.ConfirmSelected();
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        DealsViewModel? vm = this.DataContext as DealsViewModel;
        if (vm != null)
        {
            vm.CancelSelected();
        }
    }

    private void OnExportPdfClick(object? sender, RoutedEventArgs e)
    {
        DealsViewModel? vm = this.DataContext as DealsViewModel;
        if (vm != null)
        {
            vm.ExportWaybillPdf();
        }
    }
}