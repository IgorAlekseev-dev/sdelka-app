using Avalonia.Controls;
using Avalonia.Interactivity;
using Sdelka.Desktop.ViewModels;

namespace Sdelka.Desktop.Views;

public partial class OrderWindow : Window
{
    public OrderWindow()
    {
        InitializeComponent();
    }

    private void OnPayClick(object? sender, RoutedEventArgs e)
    {
        OrderViewModel? vm = this.DataContext as OrderViewModel;
        if (vm != null)
        {
            vm.ConfirmOrder();
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        this.Close();
    }

    private void OnSubscribeClick(object? sender, RoutedEventArgs e)
    {
        OrderViewModel? vm = this.DataContext as OrderViewModel;
        if (vm != null)
        {
            vm.ToggleSubscription();
        }
    }
}