using Sdelka.Domain.Enums;
using System;

namespace Sdelka.Desktop.ViewModels;

public class DealItem
{
    public Guid DealId { get; set; }
    public string TrackNumber { get; set; } = "";
    public string ProductTitle { get; set; } = "";
    public string RoleLabel { get; set; } = "";
    public bool IsBuyer { get; set; }
    public bool IsSeller { get; set; }
    public decimal TotalAmount { get; set; }
    public DealStatus Status { get; set; }
    public DeliveryType DeliveryType { get; set; }
}