using Avalonia.Media.Imaging;
using Sdelka.Domain.Entities;
using Sdelka.Domain.Enums;
using System;
using System.IO;

namespace Sdelka.Desktop.ViewModels;

public class ProductItem
{
    public Product Product { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
    public string City { get; set; } = "";
    public double WeightKg { get; set; }
    public ProductStatus Status { get; set; }
    public Bitmap? Photo { get; set; }
    public bool HasPhoto { get; set; }
    public bool NoPhoto { get; set; }

    public ProductItem(Product product)
    {
        this.Product = product;
        this.Title = product.Title;
        this.Price = product.Price;
        this.City = product.City;
        this.WeightKg = product.WeightKg;
        this.Status = product.Status;
        this.HasPhoto = false;
        this.NoPhoto = true;

        if (string.IsNullOrWhiteSpace(product.ImagePath) == false)
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "Photos");
            string fullPath = Path.Combine(folder, product.ImagePath);

            if (File.Exists(fullPath) == true)
            {
                try
                {
                    this.Photo = new Bitmap(fullPath);
                    this.HasPhoto = true;
                    this.NoPhoto = false;
                }
                catch
                {
                    this.Photo = null;
                    this.HasPhoto = false;
                    this.NoPhoto = true;
                }
            }
        }
    }
}