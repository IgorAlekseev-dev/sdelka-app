using Sdelka.Application;
using Sdelka.Domain.Entities;
using Sdelka.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Sdelka.Desktop.ViewModels;

public class DealsViewModel : ViewModelBase
{
    private OrderController? ctrl;
    private User currentUser = new User();

    private DealItem? selectedDeal;
    private bool hasSelectedDeal = false;
    private string statusMessage = "";
    private bool hasStatusMessage = false;

    private bool canShip = false;
    private bool canDeliver = false;
    private bool canConfirm = false;
    private bool canCancel = false;

    public ObservableCollection<DealItem> Deals { get; set; } = new ObservableCollection<DealItem>();
    public ObservableCollection<DealHistory> HistoryList { get; set; } = new ObservableCollection<DealHistory>();

    public User CurrentUser
    {
        get { return currentUser; }
    }

    public DealItem? SelectedDeal
    {
        get { return selectedDeal; }
        set
        {
            if (SetProperty(ref selectedDeal, value))
            {
                OnDealSelected();
            }
        }
    }

    public bool HasSelectedDeal
    {
        get { return hasSelectedDeal; }
        set { SetProperty(ref hasSelectedDeal, value); }
    }

    public string StatusMessage
    {
        get { return statusMessage; }
        set { SetProperty(ref statusMessage, value); }
    }

    public bool HasStatusMessage
    {
        get { return hasStatusMessage; }
        set { SetProperty(ref hasStatusMessage, value); }
    }

    public bool CanShip
    {
        get { return canShip; }
        set { SetProperty(ref canShip, value); }
    }

    public bool CanDeliver
    {
        get { return canDeliver; }
        set { SetProperty(ref canDeliver, value); }
    }

    public bool CanConfirm
    {
        get { return canConfirm; }
        set { SetProperty(ref canConfirm, value); }
    }

    public bool CanCancel
    {
        get { return canCancel; }
        set { SetProperty(ref canCancel, value); }
    }

    public DealsViewModel()
    {
    }

    public DealsViewModel(OrderController ctrl, User currentUser)
    {
        this.ctrl = ctrl;
        this.currentUser = currentUser;
        LoadDeals(null);
    }

    public void LoadDeals(Guid? dealIdToSelect)
    {
        if (ctrl == null)
        {
            return;
        }

        Deals.Clear();
        List<Deal> allDeals = ctrl.GetAllDeals();

        DealItem? itemToSelect = null;

        foreach (Deal d in allDeals)
        {
            Product? p = ctrl.GetProduct(d.ProductId);
            if (p == null)
            {
                continue;
            }

            bool isBuyer = (d.BuyerId == currentUser.Id);
            bool isSeller = (p.SellerId == currentUser.Id);

            if (isBuyer == false && isSeller == false)
            {
                continue;
            }

            DealItem item = new DealItem();
            item.DealId = d.Id;
            item.TrackNumber = d.TrackNumber;
            item.ProductTitle = p.Title;
            item.IsBuyer = isBuyer;
            item.IsSeller = isSeller;
            item.TotalAmount = d.TotalAmount;
            item.Status = d.Status;
            item.DeliveryType = d.DeliveryType;

            if (isBuyer == true)
            {
                item.RoleLabel = "Покупка";
            }
            else
            {
                item.RoleLabel = "Продажа";
            }

            Deals.Add(item);

            if (dealIdToSelect != null && d.Id == dealIdToSelect.Value)
            {
                itemToSelect = item;
            }
        }

        if (itemToSelect != null)
        {
            SelectedDeal = itemToSelect;
        }
        else if (Deals.Count > 0)
        {
            SelectedDeal = Deals[0];
        }
        else
        {
            SelectedDeal = null;
        }
    }

    private void OnDealSelected()
    {
        HistoryList.Clear();

        if (selectedDeal == null)
        {
            HasSelectedDeal = false;
            UpdateButtonsState();
            return;
        }

        HasSelectedDeal = true;

        if (ctrl != null)
        {
            List<DealHistory> history = ctrl.GetHistory(selectedDeal.DealId);
            foreach (DealHistory h in history)
            {
                HistoryList.Add(h);
            }
        }

        UpdateButtonsState();
    }

    private void UpdateButtonsState()
    {
        if (selectedDeal == null)
        {
            CanShip = false;
            CanDeliver = false;
            CanConfirm = false;
            CanCancel = false;
            return;
        }

        CanShip = (selectedDeal.IsSeller == true && selectedDeal.Status == DealStatus.PaidHold);
        CanDeliver = (selectedDeal.Status == DealStatus.Shipped);
        CanConfirm = (selectedDeal.IsBuyer == true && selectedDeal.Status == DealStatus.Delivered);
        CanCancel = (selectedDeal.Status != DealStatus.Completed && selectedDeal.Status != DealStatus.Canceled);
    }

    public void ShipSelected()
    {
        if (ctrl == null || selectedDeal == null)
        {
            return;
        }

        Guid id = selectedDeal.DealId;
        OrderResult res = ctrl.ShipDeal(id);
        ShowActionResult(res, "Товар отправлен (статус: Shipped).", id);
    }

    public void DeliverSelected()
    {
        if (ctrl == null || selectedDeal == null)
        {
            return;
        }

        Guid id = selectedDeal.DealId;
        OrderResult res = ctrl.DeliverDeal(id);
        ShowActionResult(res, "Товар доставлен и ждёт подтверждения (статус: Delivered).", id);
    }

    public void ConfirmSelected()
    {
        if (ctrl == null || selectedDeal == null)
        {
            return;
        }

        Guid id = selectedDeal.DealId;
        OrderResult res = ctrl.ConfirmReceipt(id);
        ShowActionResult(res, "Получение подтверждено! Деньги переведены продавцу.", id);
    }

    public void CancelSelected()
    {
        if (ctrl == null || selectedDeal == null)
        {
            return;
        }

        Guid id = selectedDeal.DealId;
        OrderResult res = ctrl.CancelDeal(id);
        ShowActionResult(res, "Сделка отменена. Деньги возвращены покупателю.", id);
    }

    private void ShowActionResult(OrderResult res, string okText, Guid dealId)
    {
        HasStatusMessage = true;
        if (res.Success == true)
        {
            StatusMessage = okText;
            LoadDeals(dealId);
        }
        else
        {
            StatusMessage = "Ошибка: " + res.ErrorMessage;
        }
    }
}