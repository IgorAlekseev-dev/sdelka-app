using Sdelka.Domain.Entities;
using Sdelka.Domain.Enums;

namespace Sdelka.Application;

public class OrderController
{
    private IDataAccess dataAccess;
    private PriceCalculator calculator;

    public OrderController(IDataAccess dataAccess)
    {
        this.dataAccess = dataAccess;
        this.calculator = new PriceCalculator();
    }

    public PriceDetails GetPriceCalculation(Product product, string buyerCity, DeliveryType deliveryType)
    {
        return calculator.Calculate(product, buyerCity, deliveryType);
    }

    public List<Deal> GetAllDeals()
    {
        return dataAccess.GetDeals();
    }

    public List<DealHistory> GetHistory(Guid dealId)
    {
        return dataAccess.GetDealHistory(dealId);
    }

    public Product? GetProduct(Guid productId)
    {
        return dataAccess.GetProductById(productId);
    }

    public User? GetUser(Guid userId)
    {
        return dataAccess.GetUserById(userId);
    }

    public OrderResult ProcessDeal(Guid productId, Guid buyerId, DeliveryType deliveryType)
    {
        OrderResult result = new OrderResult();

        Product? product = dataAccess.GetProductById(productId);
        User? buyer = dataAccess.GetUserById(buyerId);

        if (product == null || buyer == null)
        {
            result.Success = false;
            result.ErrorMessage = "Товар или пользователь не найдены.";
            return result;
        }

        if (product.Status != ProductStatus.Active)
        {
            result.Success = false;
            result.ErrorMessage = "Этот товар уже зарезервирован или продан.";
            return result;
        }

        if (product.SellerId == buyer.Id)
        {
            result.Success = false;
            result.ErrorMessage = "Нельзя купить собственный товар.";
            return result;
        }

        PriceDetails price = calculator.Calculate(product, buyer.City, deliveryType);

        if (buyer.DeductBalance(price.TotalAmount) == false)
        {
            result.Success = false;
            result.ErrorMessage = "Недостаточно средств на балансе.";
            return result;
        }

        product.Reserve();

        Random rnd = new Random();
        string trackNumber = "TRK-" + rnd.Next(100000, 999999);

        Deal deal = new Deal();
        deal.Id = Guid.NewGuid();
        deal.ProductId = product.Id;
        deal.BuyerId = buyer.Id;
        deal.TrackNumber = trackNumber;
        deal.ItemPrice = price.ItemPrice;
        deal.DeliveryFee = price.DeliveryFee;
        deal.EscrowFee = price.EscrowFee;
        deal.TotalAmount = price.TotalAmount;
        deal.DeliveryType = deliveryType;
        deal.Status = DealStatus.PaidHold;
        deal.CreatedAt = DateTime.Now;

        Transaction transaction = new Transaction();
        transaction.Id = Guid.NewGuid();
        transaction.UserId = buyer.Id;
        transaction.DealId = deal.Id;
        transaction.Type = TransactionType.Hold;
        transaction.Amount = price.TotalAmount;
        transaction.CreatedAt = DateTime.Now;

        DealHistory history = new DealHistory();
        history.Id = Guid.NewGuid();
        history.DealId = deal.Id;
        history.Status = DealStatus.PaidHold;
        history.ChangedAt = DateTime.Now;

        bool saved = dataAccess.SaveDealTransaction(deal, buyer, product, transaction, history);
        if (saved == false)
        {
            result.Success = false;
            result.ErrorMessage = "Ошибка при сохранении сделки в базу данных.";
            return result;
        }

        result.Success = true;
        result.TrackNumber = trackNumber;
        return result;
    }

    public OrderResult ShipDeal(Guid dealId)
    {
        OrderResult result = new OrderResult();
        Deal? deal = dataAccess.GetDealById(dealId);
        if (deal == null)
        {
            result.Success = false;
            result.ErrorMessage = "Сделка не найдена.";
            return result;
        }

        if (deal.Status != DealStatus.PaidHold)
        {
            result.Success = false;
            result.ErrorMessage = "Отправить можно только оплаченный заказ.";
            return result;
        }

        Product? product = dataAccess.GetProductById(deal.ProductId);
        if (product == null)
        {
            result.Success = false;
            result.ErrorMessage = "Товар не найден.";
            return result;
        }

        deal.Status = DealStatus.Shipped;

        DealHistory history = new DealHistory();
        history.Id = Guid.NewGuid();
        history.DealId = deal.Id;
        history.Status = DealStatus.Shipped;
        history.ChangedAt = DateTime.Now;

        bool saved = dataAccess.UpdateDealStatusTransaction(deal, product, history, null, null);
        result.Success = saved;
        if (saved == false)
        {
            result.ErrorMessage = "Не удалось обновить статус в базе данных.";
        }
        return result;
    }

    public OrderResult DeliverDeal(Guid dealId)
    {
        OrderResult result = new OrderResult();
        Deal? deal = dataAccess.GetDealById(dealId);
        if (deal == null)
        {
            result.Success = false;
            result.ErrorMessage = "Сделка не найдена.";
            return result;
        }

        if (deal.Status != DealStatus.Shipped)
        {
            result.Success = false;
            result.ErrorMessage = "Заказ еще не был отправлен.";
            return result;
        }

        Product? product = dataAccess.GetProductById(deal.ProductId);
        if (product == null)
        {
            result.Success = false;
            result.ErrorMessage = "Товар не найден.";
            return result;
        }

        deal.Status = DealStatus.Delivered;

        DealHistory history = new DealHistory();
        history.Id = Guid.NewGuid();
        history.DealId = deal.Id;
        history.Status = DealStatus.Delivered;
        history.ChangedAt = DateTime.Now;

        bool saved = dataAccess.UpdateDealStatusTransaction(deal, product, history, null, null);
        result.Success = saved;
        if (saved == false)
        {
            result.ErrorMessage = "Не удалось обновить статус в базе данных.";
        }
        return result;
    }

    public OrderResult ConfirmReceipt(Guid dealId)
    {
        OrderResult result = new OrderResult();
        Deal? deal = dataAccess.GetDealById(dealId);
        if (deal == null)
        {
            result.Success = false;
            result.ErrorMessage = "Сделка не найдена.";
            return result;
        }

        if (deal.Status != DealStatus.Delivered)
        {
            result.Success = false;
            result.ErrorMessage = "Подтвердить получение можно только для доставленного заказа.";
            return result;
        }

        Product? product = dataAccess.GetProductById(deal.ProductId);
        if (product == null)
        {
            result.Success = false;
            result.ErrorMessage = "Товар не найден.";
            return result;
        }

        User? seller = dataAccess.GetUserById(product.SellerId);
        if (seller == null)
        {
            result.Success = false;
            result.ErrorMessage = "Продавец не найден.";
            return result;
        }

        deal.Status = DealStatus.Completed;
        product.MarkAsSold();
        seller.TopUpBalance(deal.ItemPrice);

        Transaction payout = new Transaction();
        payout.Id = Guid.NewGuid();
        payout.UserId = seller.Id;
        payout.DealId = deal.Id;
        payout.Type = TransactionType.Payout;
        payout.Amount = deal.ItemPrice;
        payout.CreatedAt = DateTime.Now;

        DealHistory history = new DealHistory();
        history.Id = Guid.NewGuid();
        history.DealId = deal.Id;
        history.Status = DealStatus.Completed;
        history.ChangedAt = DateTime.Now;

        bool saved = dataAccess.UpdateDealStatusTransaction(deal, product, history, seller, payout);
        result.Success = saved;
        if (saved == false)
        {
            result.ErrorMessage = "Ошибка при переводе денег продавцу.";
        }
        return result;
    }

    public OrderResult CancelDeal(Guid dealId)
    {
        OrderResult result = new OrderResult();
        Deal? deal = dataAccess.GetDealById(dealId);
        if (deal == null)
        {
            result.Success = false;
            result.ErrorMessage = "Сделка не найдена.";
            return result;
        }

        if (deal.Status == DealStatus.Completed || deal.Status == DealStatus.Canceled)
        {
            result.Success = false;
            result.ErrorMessage = "Нельзя отменить уже завершенную или отмененную сделку.";
            return result;
        }

        Product? product = dataAccess.GetProductById(deal.ProductId);
        User? buyer = dataAccess.GetUserById(deal.BuyerId);
        if (product == null || buyer == null)
        {
            result.Success = false;
            result.ErrorMessage = "Товар или покупатель не найдены.";
            return result;
        }

        deal.Status = DealStatus.Canceled;
        product.Status = ProductStatus.Active;
        buyer.TopUpBalance(deal.TotalAmount);

        Transaction refund = new Transaction();
        refund.Id = Guid.NewGuid();
        refund.UserId = buyer.Id;
        refund.DealId = deal.Id;
        refund.Type = TransactionType.Refund;
        refund.Amount = deal.TotalAmount;
        refund.CreatedAt = DateTime.Now;

        DealHistory history = new DealHistory();
        history.Id = Guid.NewGuid();
        history.DealId = deal.Id;
        history.Status = DealStatus.Canceled;
        history.ChangedAt = DateTime.Now;

        bool saved = dataAccess.UpdateDealStatusTransaction(deal, product, history, buyer, refund);
        result.Success = saved;
        if (saved == false)
        {
            result.ErrorMessage = "Ошибка при отмене заказа.";
        }
        return result;
    }
}