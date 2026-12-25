using Sdelka.Domain.Entities;
using Sdelka.Domain.Enums;

namespace Sdelka.Application;

public class ProductController
{
    private IDataAccess dataAccess;

    public ProductController(IDataAccess dataAccess)
    {
        this.dataAccess = dataAccess;
    }

    public string PublishProduct(Guid sellerId, Guid categoryId, string title, string description, decimal price, double weightKg, string city, string imagePath)
    {
        if (string.IsNullOrWhiteSpace(title) == true)
        {
            return "Введите название товара.";
        }

        if (price <= 0)
        {
            return "Цена должна быть больше нуля.";
        }

        if (weightKg <= 0)
        {
            return "Вес товара должен быть больше нуля.";
        }

        if (string.IsNullOrWhiteSpace(city) == true)
        {
            return "Укажите город отправки.";
        }

        Product product = new Product();
        product.Id = Guid.NewGuid();
        product.SellerId = sellerId;
        product.CategoryId = categoryId;
        product.Title = title.Trim();
        product.Description = description.Trim();
        product.Price = price;
        product.WeightKg = weightKg;
        product.City = city.Trim();
        product.Status = ProductStatus.Active;
        product.CreatedAt = DateTime.Now;
        product.ImagePath = imagePath;

        User? seller = dataAccess.GetUserById(sellerId);
        string sellerName = "Продавец";
        if (seller != null)
        {
            sellerName = seller.FullName;
        }

        List<Subscription> subscribers = dataAccess.GetSellerSubscribers(sellerId);
        List<Notification> notifications = new List<Notification>();

        foreach (Subscription sub in subscribers)
        {
            Notification note = new Notification();
            note.Id = Guid.NewGuid();
            note.UserId = sub.BuyerId;
            note.Title = "Новый товар у продавца " + sellerName;
            note.Message = product.Title + " — " + product.Price.ToString("N0") + " ₽";
            note.IsRead = false;
            note.CreatedAt = DateTime.Now;
            notifications.Add(note);
        }

        bool saved = dataAccess.SaveProductWithNotifications(product, notifications);
        if (saved == false)
        {
            return "Не удалось сохранить объявление в базу данных.";
        }

        return "";
    }

    public bool IsSubscribed(Guid buyerId, Guid sellerId)
    {
        return dataAccess.IsSubscribed(buyerId, sellerId);
    }

    public bool ToggleSubscription(Guid buyerId, Guid sellerId)
    {
        if (buyerId == sellerId)
        {
            return false;
        }

        if (dataAccess.IsSubscribed(buyerId, sellerId) == true)
        {
            dataAccess.RemoveSubscription(buyerId, sellerId);
            return false;
        }
        else
        {
            Subscription sub = new Subscription();
            sub.Id = Guid.NewGuid();
            sub.BuyerId = buyerId;
            sub.SellerId = sellerId;
            dataAccess.AddSubscription(sub);
            return true;
        }
    }

    public List<Notification> GetUnreadNotifications(Guid userId)
    {
        return dataAccess.GetUnreadNotifications(userId);
    }

    public void MarkAsRead(Guid notificationId)
    {
        dataAccess.MarkNotificationAsRead(notificationId);
    }
}