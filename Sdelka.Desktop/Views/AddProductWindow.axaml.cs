using Avalonia.Controls;
using Avalonia.Interactivity;
using Sdelka.Desktop.ViewModels;

namespace Sdelka.Desktop.Views;

public partial class AddProductWindow : Window
{
    public AddProductWindow()
    {
        InitializeComponent();
    }

    private void OnPublishClick(object? sender, RoutedEventArgs e)
    {
        AddProductViewModel? vm = this.DataContext as AddProductViewModel;
        if (vm != null)
        {
            bool ok = vm.Publish();
            if (ok == true)
            {
                this.Close();
            }
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        this.Close();
    }
}