using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Sdelka.Desktop.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
    }

    private void OnSelectClick(object? sender, RoutedEventArgs e)
    {
        this.Close();
    }
}