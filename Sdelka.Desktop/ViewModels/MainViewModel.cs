using Sdelka.Application;
using Sdelka.Domain.Entities;
using Sdelka.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Sdelka.Desktop.ViewModels;

public class MainViewModel : ViewModelBase
{
    private IDataAccess? dataAccess;
    private OrderController? orderController;
    private ProductController? productController;
    private IReportService? reportService;
    private List<Product> allProducts = new List<Product>();
    private Guid? selectedCategoryId = null;

    private string searchText = "";
    private User currentUser = new User();

    private string currentUserName = "";
    private string currentCity = "";
    private decimal currentBalance = 0;
    private bool hasNotifications = false;
    private bool isAdmin = false;
    private string reportMessage = "";
    private bool hasReportMessage = false;

    public ObservableCollection<Category> Categories { get; set; } = new ObservableCollection<Category>();
    public ObservableCollection<ProductItem> Products { get; set; } = new ObservableCollection<ProductItem>();
    public ObservableCollection<Notification> UnreadNotifications { get; set; } = new ObservableCollection<Notification>();

    public string SearchText
    {
        get { return searchText; }
        set
        {
            if (SetProperty(ref searchText, value))
            {
                ApplyFilter();
            }
        }
    }

    public User CurrentUser
    {
        get { return currentUser; }
        set { SetProperty(ref currentUser, value); }
    }

    public string CurrentUserName
    {
        get { return currentUserName; }
        set { SetProperty(ref currentUserName, value); }
    }

    public string CurrentCity
    {
        get { return currentCity; }
        set { SetProperty(ref currentCity, value); }
    }

    public decimal CurrentBalance
    {
        get { return currentBalance; }
        set { SetProperty(ref currentBalance, value); }
    }

    public bool HasNotifications
    {
        get { return hasNotifications; }
        set { SetProperty(ref hasNotifications, value); }
    }

    public bool IsAdmin
    {
        get { return isAdmin; }
        set { SetProperty(ref isAdmin, value); }
    }

    public string ReportMessage
    {
        get { return reportMessage; }
        set { SetProperty(ref reportMessage, value); }
    }

    public bool HasReportMessage
    {
        get { return hasReportMessage; }
        set { SetProperty(ref hasReportMessage, value); }
    }

    public MainViewModel()
    {
    }

    public MainViewModel(IDataAccess dataAccess, OrderController orderController, ProductController productController, IReportService reportService)
    {
        this.dataAccess = dataAccess;
        this.orderController = orderController;
        this.productController = productController;
        this.reportService = reportService;
        LoadData();
    }

    public void LoadData()
    {
        if (dataAccess == null)
        {
            return;
        }

        List<Category> dbCategories = dataAccess.GetCategories();
        Categories.Clear();
        foreach (Category c in dbCategories)
        {
            Categories.Add(c);
        }

        allProducts = dataAccess.GetProducts();

        if (currentUser.Id == Guid.Empty)
        {
            List<User> users = dataAccess.GetUsers();
            if (users.Count > 0)
            {
                CurrentUser = users[0];
            }
        }
        else
        {
            User? freshUser = dataAccess.GetUserById(currentUser.Id);
            if (freshUser != null)
            {
                CurrentUser = freshUser;
            }
        }

        CurrentUserName = CurrentUser.FullName;
        CurrentCity = CurrentUser.City;
        CurrentBalance = CurrentUser.Balance;

        if (CurrentUser.Role == UserRole.Admin)
        {
            IsAdmin = true;
        }
        else
        {
            IsAdmin = false;
            HasReportMessage = false;
        }

        ApplyFilter();
        LoadNotifications();
    }

    public void LoadNotifications()
    {
        UnreadNotifications.Clear();

        if (productController == null || CurrentUser.Id == Guid.Empty)
        {
            HasNotifications = false;
            return;
        }

        List<Notification> list = productController.GetUnreadNotifications(CurrentUser.Id);
        foreach (Notification n in list)
        {
            UnreadNotifications.Add(n);
        }

        if (UnreadNotifications.Count > 0)
        {
            HasNotifications = true;
        }
        else
        {
            HasNotifications = false;
        }
    }

    public void CheckNewNotifications()
    {
        if (productController == null || CurrentUser.Id == Guid.Empty)
        {
            return;
        }

        List<Notification> list = productController.GetUnreadNotifications(CurrentUser.Id);

        if (list.Count != UnreadNotifications.Count)
        {
            LoadNotifications();

            if (dataAccess != null && list.Count > 0)
            {
                allProducts = dataAccess.GetProducts();
                ApplyFilter();
            }
        }
    }

    public void MarkNotificationRead(Notification note)
    {
        if (productController == null)
        {
            return;
        }

        productController.MarkAsRead(note.Id);
        UnreadNotifications.Remove(note);

        if (UnreadNotifications.Count == 0)
        {
            HasNotifications = false;
        }
    }

    public void SelectCategory(Category? category)
    {
        if (category == null)
        {
            selectedCategoryId = null;
        }
        else
        {
            selectedCategoryId = category.Id;
        }
        ApplyFilter();
    }

    public void ApplyFilter()
    {
        Products.Clear();

        foreach (Product p in allProducts)
        {
            if (selectedCategoryId != null && p.CategoryId != selectedCategoryId.Value)
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(searchText) == false)
            {
                if (p.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) == false)
                {
                    continue;
                }
            }

            Products.Add(new ProductItem(p));
        }
    }

    public IDataAccess? GetDataAccess()
    {
        return dataAccess;
    }

    public OrderController? GetOrderController()
    {
        return orderController;
    }

    public ProductController? GetProductController()
    {
        return productController;
    }

    public IReportService? GetReportService()
    {
        return reportService;
    }

    public void ExportFinancialReportExcel()
    {
        if (dataAccess == null || reportService == null)
        {
            return;
        }

        try
        {
            List<Deal> allDeals = dataAccess.GetDeals();
            List<Product> allProducts = dataAccess.GetProducts();
            List<User> allUsers = dataAccess.GetUsers();

            string path = reportService.CreateFinancialReportExcel(allDeals, allProducts, allUsers);
            ReportMessage = "Финансовый отчёт сохранён: " + path;
            HasReportMessage = true;
        }
        catch (Exception ex)
        {
            ReportMessage = "Ошибка создания Excel-отчёта: " + ex.Message;
            HasReportMessage = true;
        }
    }

    public void HideReportMessage()
    {
        HasReportMessage = false;
        ReportMessage = "";
    }
}