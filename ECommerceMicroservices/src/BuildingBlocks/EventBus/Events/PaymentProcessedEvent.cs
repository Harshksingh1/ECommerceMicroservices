namespace EventBus.Events;

public record PaymentProcessedEvent
{
    public Guid OrderId { get; init; }
    public Guid PaymentId { get; init; }
    public bool IsSuccess { get; init; }
    public string TransactionId { get; init; } = string.Empty;
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
