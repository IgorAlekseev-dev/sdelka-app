using Sdelka.Domain.Enums;

namespace Sdelka.Domain.Entities;

public class DealHistory
{
    public Guid Id { get; set; }
    public Guid DealId { get; set; }
    public DealStatus Status { get; set; }
    public DateTime ChangedAt { get; set; }
}