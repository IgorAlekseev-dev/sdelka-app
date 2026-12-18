using Sdelka.Domain.Entities;

namespace Sdelka.Application;

public interface IDataAccess
{
    List<Category> GetCategories();
    List<Product> GetProducts();
    List<User> GetUsers();
    User? GetUserById(Guid id);
    Product? GetProductById(Guid id);
    void UpdateUserBalance(Guid userId, decimal newBalance);
    bool SaveDealTransaction(Deal deal, User buyer, Product product, Transaction transaction, DealHistory history);

    List<Deal> GetDeals();
    Deal? GetDealById(Guid id);
    List<DealHistory> GetDealHistory(Guid dealId);
    bool UpdateDealStatusTransaction(Deal deal, Product product, DealHistory history, User? userToUpdate, Transaction? transaction);

    bool SaveProductWithNotifications(Product product, List<Notification> notifications);
    bool IsSubscribed(Guid buyerId, Guid sellerId);
    void AddSubscription(Subscription subscription);
    void RemoveSubscription(Guid buyerId, Guid sellerId);
    List<Subscription> GetSellerSubscribers(Guid sellerId);
    List<Notification> GetUnreadNotifications(Guid userId);
    void MarkNotificationAsRead(Guid notificationId);
}