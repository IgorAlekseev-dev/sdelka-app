using Sdelka.Application;
using Sdelka.Domain.Entities;

namespace Sdelka.Infrastructure;

public class DataAccess : IDataAccess
{
    private SdelkaDbContext db;

    public DataAccess(string connectionString)
    {
        this.db = new SdelkaDbContext(connectionString);
    }

    public List<Category> GetCategories()
    {
        return db.Categories.ToList();
    }

    public List<Product> GetProducts()
    {
        return db.Products.ToList();
    }

    public List<User> GetUsers()
    {
        return db.Users.ToList();
    }

    public User? GetUserById(Guid id)
    {
        return db.Users.Find(id);
    }

    public Product? GetProductById(Guid id)
    {
        return db.Products.Find(id);
    }

    public void UpdateUserBalance(Guid userId, decimal newBalance)
    {
        User? user = db.Users.Find(userId);
        if (user != null)
        {
            user.Balance = newBalance;
            db.SaveChanges();
        }
    }

    public bool SaveDealTransaction(Deal deal, User buyer, Product product, Transaction transaction, DealHistory history)
    {
        using (var tx = db.Database.BeginTransaction())
        {
            try
            {
                db.Users.Update(buyer);
                db.Products.Update(product);
                db.Deals.Add(deal);
                db.SaveChanges();

                db.Transactions.Add(transaction);
                db.DealHistories.Add(history);

                db.SaveChanges();
                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                db.ChangeTracker.Clear();
                return false;
            }
        }
    }

    public List<Deal> GetDeals()
    {
        return db.Deals.ToList();
    }

    public Deal? GetDealById(Guid id)
    {
        return db.Deals.Find(id);
    }

    public List<DealHistory> GetDealHistory(Guid dealId)
    {
        List<DealHistory> all = db.DealHistories.ToList();
        List<DealHistory> result = new List<DealHistory>();

        foreach (DealHistory item in all)
        {
            if (item.DealId == dealId)
            {
                result.Add(item);
            }
        }

        return result;
    }

    public bool UpdateDealStatusTransaction(Deal deal, Product product, DealHistory history, User? userToUpdate, Transaction? transaction)
    {
        using (var tx = db.Database.BeginTransaction())
        {
            try
            {
                db.Deals.Update(deal);
                db.Products.Update(product);
                db.DealHistories.Add(history);

                if (userToUpdate != null)
                {
                    db.Users.Update(userToUpdate);
                }

                if (transaction != null)
                {
                    db.Transactions.Add(transaction);
                }

                db.SaveChanges();
                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                db.ChangeTracker.Clear();
                return false;
            }
        }
    }

    public bool SaveProductWithNotifications(Product product, List<Notification> notifications)
    {
        using (var tx = db.Database.BeginTransaction())
        {
            try
            {
                db.Products.Add(product);

                foreach (Notification n in notifications)
                {
                    db.Notifications.Add(n);
                }

                db.SaveChanges();
                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                db.ChangeTracker.Clear();
                return false;
            }
        }
    }

    public bool IsSubscribed(Guid buyerId, Guid sellerId)
    {
        List<Subscription> all = db.Subscriptions.ToList();
        foreach (Subscription s in all)
        {
            if (s.BuyerId == buyerId && s.SellerId == sellerId)
            {
                return true;
            }
        }
        return false;
    }

    public void AddSubscription(Subscription subscription)
    {
        if (IsSubscribed(subscription.BuyerId, subscription.SellerId) == false)
        {
            db.Subscriptions.Add(subscription);
            db.SaveChanges();
        }
    }

    public void RemoveSubscription(Guid buyerId, Guid sellerId)
    {
        List<Subscription> all = db.Subscriptions.ToList();
        foreach (Subscription s in all)
        {
            if (s.BuyerId == buyerId && s.SellerId == sellerId)
            {
                db.Subscriptions.Remove(s);
                db.SaveChanges();
                break;
            }
        }
    }

    public List<Subscription> GetSellerSubscribers(Guid sellerId)
    {
        List<Subscription> all = db.Subscriptions.ToList();
        List<Subscription> result = new List<Subscription>();

        foreach (Subscription s in all)
        {
            if (s.SellerId == sellerId)
            {
                result.Add(s);
            }
        }

        return result;
    }

    public List<Notification> GetUnreadNotifications(Guid userId)
    {
        List<Notification> all = db.Notifications.ToList();
        List<Notification> result = new List<Notification>();

        foreach (Notification n in all)
        {
            if (n.UserId == userId && n.IsRead == false)
            {
                result.Add(n);
            }
        }

        return result;
    }

    public void MarkNotificationAsRead(Guid notificationId)
    {
        Notification? item = db.Notifications.Find(notificationId);
        if (item != null)
        {
            item.MarkAsRead();
            db.SaveChanges();
        }
    }
}