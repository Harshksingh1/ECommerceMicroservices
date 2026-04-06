using EventBus.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using NotificationService.Infrastructure.Services;

namespace NotificationService.Infrastructure.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
{
    private readonly NotificationEmailService _email;
    private readonly NotificationSmsService _sms;
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(NotificationEmailService email, NotificationSmsService sms, ILogger<OrderCreatedConsumer> logger)
    {
        _email = email;
        _sms = sms;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var evt = context.Message;
        _logger.LogInformation("Order created notification for {OrderId}", evt.OrderId);

        var body = $"""
            <h2>Order Confirmed!</h2>
            <p>Your order <strong>{evt.OrderId}</strong> has been placed successfully.</p>
            <p>Total Amount: ₹{evt.TotalAmount:F2}</p>
            """;

        if (!string.IsNullOrEmpty(evt.UserEmail))
            await _email.SendAsync(evt.UserEmail, "Order Confirmed - ECommerce", body);

        if (!string.IsNullOrEmpty(evt.UserPhone))
        {
            await _sms.SendSmsAsync(evt.UserPhone, $"Your order {evt.OrderId} is confirmed. Total: ₹{evt.TotalAmount:F2}");
            await _sms.SendWhatsAppAsync(evt.UserPhone, $"✅ Order Confirmed!\nOrder ID: {evt.OrderId}\nTotal: ₹{evt.TotalAmount:F2}");
        }
    }
}
