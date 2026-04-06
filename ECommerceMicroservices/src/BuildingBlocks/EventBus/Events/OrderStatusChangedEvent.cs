namespace EventBus.Events;

public record OrderStatusChangedEvent
{
    public Guid OrderId { get; init; }
    public string Status { get; init; } = string.Empty;
    public string UserEmail { get; init; } = string.Empty;
    public string UserPhone { get; init; } = string.Empty;
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
