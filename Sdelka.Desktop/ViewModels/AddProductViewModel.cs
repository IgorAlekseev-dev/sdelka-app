using Sdelka.Application;
using Sdelka.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;

namespace Sdelka.Desktop.ViewModels;

public class AddProductViewModel : ViewModelBase
{
    private ProductController? productCtrl;
    private User currentSeller = new User();

    private Category? selectedCategory;
    private string title = "";
    private string description = "";
    private string priceText = "";
    private string weightText = "";
    private string city = "";
    private string selectedPhotoPath = "";
    private string photoFileName = "Файл не выбран";
    private string errorMessage = "";
    private bool hasError = false;

    public ObservableCollection<Category> Categories { get; set; } = new ObservableCollection<Category>();

    public Category? SelectedCategory
    {
        get { return selectedCategory; }
        set { SetProperty(ref selectedCategory, value); }
    }

    public string Title
    {
        get { return title; }
        set { SetProperty(ref title, value); }
    }

    public string Description
    {
        get { return description; }
        set { SetProperty(ref description, value); }
    }

    public string PriceText
    {
        get { return priceText; }
        set { SetProperty(ref priceText, value); }
    }

    public string WeightText
    {
        get { return weightText; }
        set { SetProperty(ref weightText, value); }
    }

    public string City
    {
        get { return city; }
        set { SetProperty(ref city, value); }
    }

    public string PhotoFileName
    {
        get { return photoFileName; }
        set { SetProperty(ref photoFileName, value); }
    }

    public string ErrorMessage
    {
        get { return errorMessage; }
        set { SetProperty(ref errorMessage, value); }
    }

    public bool HasError
    {
        get { return hasError; }
        set { SetProperty(ref hasError, value); }
    }

    public AddProductViewModel()
    {
    }

    public AddProductViewModel(IDataAccess dataAccess, ProductController productCtrl, User currentSeller)
    {
        this.productCtrl = productCtrl;
        this.currentSeller = currentSeller;
        this.city = currentSeller.City;

        List<Category> list = dataAccess.GetCategories();
        foreach (Category c in list)
        {
            Categories.Add(c);
        }

        if (Categories.Count > 0)
        {
            SelectedCategory = Categories[0];
        }
    }

    public void SetPhotoPath(string fullPath)
    {
        selectedPhotoPath = fullPath;
        PhotoFileName = Path.GetFileName(fullPath);
    }

    public bool Publish()
    {
        if (productCtrl == null)
        {
            return false;
        }

        HasError = false;
        ErrorMessage = "";

        if (selectedCategory == null)
        {
            HasError = true;
            ErrorMessage = "Выберите категорию товара.";
            return false;
        }

        string cleanPrice = priceText.Replace(',', '.').Trim();
        decimal parsedPrice = 0;
        bool priceOk = decimal.TryParse(cleanPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out parsedPrice);
        if (priceOk == false)
        {
            HasError = true;
            ErrorMessage = "Введите корректную цену числом.";
            return false;
        }

        string cleanWeight = weightText.Replace(',', '.').Trim();
        double parsedWeight = 0;
        bool weightOk = double.TryParse(cleanWeight, NumberStyles.Any, CultureInfo.InvariantCulture, out parsedWeight);
        if (weightOk == false)
        {
            HasError = true;
            ErrorMessage = "Введите корректный вес (например, 1.5).";
            return false;
        }

        string savedFileName = "";
        if (string.IsNullOrEmpty(selectedPhotoPath) == false && File.Exists(selectedPhotoPath) == true)
        {
            try
            {
                string photosFolder = Path.Combine(AppContext.BaseDirectory, "Photos");
                if (Directory.Exists(photosFolder) == false)
                {
                    Directory.CreateDirectory(photosFolder);
                }

                string ext = Path.GetExtension(selectedPhotoPath);
                savedFileName = Guid.NewGuid().ToString() + ext;
                string destPath = Path.Combine(photosFolder, savedFileName);
                File.Copy(selectedPhotoPath, destPath, true);
            }
            catch
            {
                savedFileName = "";
            }
        }

        string error = productCtrl.PublishProduct(
            currentSeller.Id,
            selectedCategory.Id,
            title,
            description,
            parsedPrice,
            parsedWeight,
            city,
            savedFileName
        );

        if (error != "")
        {
            HasError = true;
            ErrorMessage = error;
            return false;
        }

        return true;
    }
}