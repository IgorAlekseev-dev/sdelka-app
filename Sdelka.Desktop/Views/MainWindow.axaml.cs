using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Sdelka.Application;
using Sdelka.Desktop.ViewModels;
using Sdelka.Domain.Entities;
using System;

namespace Sdelka.Desktop.Views;

public partial class MainWindow : Window
{
    private DispatcherTimer notificationTimer;

    public MainWindow()
    {
        InitializeComponent();

        notificationTimer = new DispatcherTimer();
        notificationTimer.Interval = TimeSpan.FromSeconds(3);
        notificationTimer.Tick += OnNotificationTimerTick;
        notificationTimer.Start();
    }

    private void OnNotificationTimerTick(object? sender, EventArgs e)
    {
        MainViewModel? vm = this.DataContext as MainViewModel;
        if (vm != null)
        {
            vm.CheckNewNotifications();
        }
    }


    private void OnAllCategoriesClick(object? sender, RoutedEventArgs e)
    {
        MainViewModel? vm = this.DataContext as MainViewModel;
        if (vm != null)
        {
            vm.SelectCategory(null);
        }
    }

    private void OnCategoryClick(object? sender, RoutedEventArgs e)
    {
        Button? btn = sender as Button;
        if (btn == null)
        {
            return;
        }

        Category? category = btn.DataContext as Category;
        MainViewModel? vm = this.DataContext as MainViewModel;
        if (vm != null && category != null)
        {
            vm.SelectCategory(category);
        }
    }

    private void OnSearchClick(object? sender, RoutedEventArgs e)
    {
        MainViewModel? vm = this.DataContext as MainViewModel;
        if (vm != null)
        {
            vm.ApplyFilter();
        }
    }

    private async void OnSettingsClick(object? sender, RoutedEventArgs e)
    {
        MainViewModel? mainVm = this.DataContext as MainViewModel;
        if (mainVm == null)
        {
            return;
        }

        IDataAccess? dataAccess = mainVm.GetDataAccess();
        if (dataAccess == null)
        {
            return;
        }

        SettingsViewModel settingsVm = new SettingsViewModel(dataAccess, mainVm.CurrentUser);
        SettingsWindow window = new SettingsWindow();
        window.DataContext = settingsVm;

        await window.ShowDialog(this);

        if (settingsVm.SelectedUser != null)
        {
            mainVm.CurrentUser = settingsVm.SelectedUser;
            mainVm.LoadData();
        }
    }

    private async void OnProductClick(object? sender, RoutedEventArgs e)
    {
        Button? btn = sender as Button;
        if (btn == null)
        {
            return;
        }

        ProductItem? item = btn.DataContext as ProductItem;
        MainViewModel? mainVm = this.DataContext as MainViewModel;
        if (item == null || mainVm == null)
        {
            return;
        }

        Product product = item.Product;

        OrderController? orderController = mainVm.GetOrderController();
        ProductController? productController = mainVm.GetProductController();
        if (orderController == null || productController == null)
        {
            return;
        }

        OrderViewModel orderVm = new OrderViewModel(orderController, productController, product, mainVm.CurrentUser);
        OrderWindow orderWindow = new OrderWindow();
        orderWindow.DataContext = orderVm;

        await orderWindow.ShowDialog(this);

        mainVm.LoadData();
    }

    private async void OnDealsClick(object? sender, RoutedEventArgs e)
    {
        MainViewModel? mainVm = this.DataContext as MainViewModel;
        if (mainVm == null)
        {
            return;
        }

        OrderController? orderController = mainVm.GetOrderController();
        IReportService? reportService = mainVm.GetReportService();
        if (orderController == null || reportService == null)
        {
            return;
        }

        DealsViewModel dealsVm = new DealsViewModel(orderController, mainVm.CurrentUser, reportService);
        DealsWindow dealsWindow = new DealsWindow();
        dealsWindow.DataContext = dealsVm;

        await dealsWindow.ShowDialog(this);

        mainVm.LoadData();
    }

    private async void OnAddProductClick(object? sender, RoutedEventArgs e)
    {
        MainViewModel? mainVm = this.DataContext as MainViewModel;
        if (mainVm == null)
        {
            return;
        }

        IDataAccess? dataAccess = mainVm.GetDataAccess();
        ProductController? productController = mainVm.GetProductController();
        if (dataAccess == null || productController == null)
        {
            return;
        }

        AddProductViewModel addVm = new AddProductViewModel(dataAccess, productController, mainVm.CurrentUser);
        AddProductWindow addWindow = new AddProductWindow();
        addWindow.DataContext = addVm;

        await addWindow.ShowDialog(this);

        mainVm.LoadData();
    }

    private void OnDismissNotificationClick(object? sender, RoutedEventArgs e)
    {
        Button? btn = sender as Button;
        if (btn == null)
        {
            return;
        }

        Notification? note = btn.DataContext as Notification;
        MainViewModel? mainVm = this.DataContext as MainViewModel;
        if (note != null && mainVm != null)
        {
            mainVm.MarkNotificationRead(note);
        }
    }

    private void OnExportExcelClick(object? sender, RoutedEventArgs e)
    {
        MainViewModel? mainVm = this.DataContext as MainViewModel;
        if (mainVm != null)
        {
            mainVm.ExportFinancialReportExcel();
        }
    }

    private void OnHideReportMessageClick(object? sender, RoutedEventArgs e)
    {
        MainViewModel? mainVm = this.DataContext as MainViewModel;
        if (mainVm != null)
        {
            mainVm.HideReportMessage();
        }
    }
}