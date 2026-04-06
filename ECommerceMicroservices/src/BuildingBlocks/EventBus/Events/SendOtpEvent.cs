namespace EventBus.Events;

public record SendOtpEvent
{
    public string Destination { get; init; } = string.Empty; // email or phone
    public string OtpCode { get; init; } = string.Empty;
    public string Channel { get; init; } = "email"; // email | sms | whatsapp
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
