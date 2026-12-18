namespace Sdelka.Domain.Entities;

public class Subscription
{
    public Guid Id { get; set; }
    public Guid BuyerId { get; set; }
    public Guid SellerId { get; set; }
}