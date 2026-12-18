using Sdelka.Application;
using Sdelka.Domain.Entities;
using Sdelka.Domain.Enums;

namespace Sdelka.Desktop.ViewModels;

public class OrderViewModel : ViewModelBase
{
    private OrderController ctrl;
    private ProductController? productCtrl;
    private Product product;
    private User buyer;
    private DeliveryType selectedDeliveryType;
    private PriceDetails priceDetails;

    private decimal buyerBalance = 0;
    private bool isPickup = true;
    private bool isCourier = false;
    private string errorMessage = "";
    private bool hasError = false;
    private string successMessage = "";
    private bool isSuccess = false;
    private bool canPay = true;

    private string sellerName = "";
    private string subscribeButtonText = "Подписаться на продавца";
    private bool canSubscribe = false;

    public Product CurrentProduct
    {
        get { return product; }
    }

    public User CurrentBuyer
    {
        get { return buyer; }
    }

    public decimal BuyerBalance
    {
        get { return buyerBalance; }
        set { SetProperty(ref buyerBalance, value); }
    }

    public PriceDetails PriceDetails
    {
        get { return priceDetails; }
        set { SetProperty(ref priceDetails, value); }
    }

    public bool IsPickup
    {
        get { return isPickup; }
        set
        {
            if (SetProperty(ref isPickup, value))
            {
                if (value == true)
                {
                    SelectDeliveryType(DeliveryType.Pickup);
                }
            }
        }
    }

    public bool IsCourier
    {
        get { return isCourier; }
        set
        {
            if (SetProperty(ref isCourier, value))
            {
                if (value == true)
                {
                    SelectDeliveryType(DeliveryType.Courier);
                }
            }
        }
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

    public string SuccessMessage
    {
        get { return successMessage; }
        set { SetProperty(ref successMessage, value); }
    }

    public bool IsSuccess
    {
        get { return isSuccess; }
        set { SetProperty(ref isSuccess, value); }
    }

    public bool CanPay
    {
        get { return canPay; }
        set { SetProperty(ref canPay, value); }
    }

    public string SellerName
    {
        get { return sellerName; }
        set { SetProperty(ref sellerName, value); }
    }

    public string SubscribeButtonText
    {
        get { return subscribeButtonText; }
        set { SetProperty(ref subscribeButtonText, value); }
    }

    public bool CanSubscribe
    {
        get { return canSubscribe; }
        set { SetProperty(ref canSubscribe, value); }
    }

    public OrderViewModel()
    {
        this.ctrl = null!;
        this.product = new Product();
        this.buyer = new User();
        this.priceDetails = new PriceDetails();
    }

    public OrderViewModel(OrderController ctrl, Product product, User buyer)
    {
        this.ctrl = ctrl;
        this.product = product;
        this.buyer = buyer;
        this.priceDetails = new PriceDetails();
        InitOrder(ctrl, null, product, buyer);
    }

    public OrderViewModel(OrderController ctrl, ProductController productCtrl, Product product, User buyer)
    {
        this.ctrl = ctrl;
        this.productCtrl = productCtrl;
        this.product = product;
        this.buyer = buyer;
        this.priceDetails = new PriceDetails();
        InitOrder(ctrl, productCtrl, product, buyer);
    }

    private void InitOrder(OrderController ctrl, ProductController? productCtrl, Product product, User buyer)
    {
        this.ctrl = ctrl;
        this.productCtrl = productCtrl;
        this.product = product;
        this.buyer = buyer;
        this.buyerBalance = buyer.Balance;
        this.selectedDeliveryType = DeliveryType.Pickup;
        this.priceDetails = ctrl.GetPriceCalculation(product, buyer.City, DeliveryType.Pickup);

        User? seller = ctrl.GetUser(product.SellerId);
        if (seller != null)
        {
            SellerName = seller.FullName;
        }

        if (productCtrl != null && product.SellerId != buyer.Id)
        {
            CanSubscribe = true;
            bool subscribed = productCtrl.IsSubscribed(buyer.Id, product.SellerId);
            UpdateSubscribeText(subscribed);
        }

        if (product.Status != ProductStatus.Active)
        {
            CanPay = false;
            HasError = true;
            ErrorMessage = "Этот товар уже зарезервирован или продан.";
        }
        else if (product.SellerId == buyer.Id)
        {
            CanPay = false;
            HasError = true;
            ErrorMessage = "Вы являетесь продавцом этого товара.";
        }
    }

    public void ToggleSubscription()
    {
        if (productCtrl == null)
        {
            return;
        }

        bool subscribed = productCtrl.ToggleSubscription(buyer.Id, product.SellerId);
        UpdateSubscribeText(subscribed);
    }

    private void UpdateSubscribeText(bool isSubscribed)
    {
        if (isSubscribed == true)
        {
            SubscribeButtonText = "Вы подписаны (отписаться)";
        }
        else
        {
            SubscribeButtonText = "Подписаться на продавца";
        }
    }

    public void SelectDeliveryType(DeliveryType deliveryType)
    {
        selectedDeliveryType = deliveryType;
        if (ctrl != null)
        {
            PriceDetails = ctrl.GetPriceCalculation(product, buyer.City, deliveryType);
        }
    }

    public void ConfirmOrder()
    {
        if (ctrl == null)
        {
            return;
        }

        HasError = false;
        ErrorMessage = "";

        OrderResult result = ctrl.ProcessDeal(product.Id, buyer.Id, selectedDeliveryType);
        ShowResult(result);
    }

    private void ShowResult(OrderResult result)
    {
        if (result.Success == true)
        {
            IsSuccess = true;
            CanPay = false;
            BuyerBalance = buyerBalance - priceDetails.TotalAmount;
            SuccessMessage = "Заказ успешно оформлен! Трек-номер: " + result.TrackNumber;
        }
        else
        {
            HasError = true;
            ErrorMessage = result.ErrorMessage;
        }
    }
}