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
                db.Transactions.Add(transaction);
                db.DealHistories.Add(history);

                db.SaveChanges();
                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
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
                return false;
            }
        }
    }
}