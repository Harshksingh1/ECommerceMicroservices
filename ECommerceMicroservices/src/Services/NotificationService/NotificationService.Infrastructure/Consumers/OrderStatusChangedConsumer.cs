using EventBus.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using NotificationService.Infrastructure.Services;

namespace NotificationService.Infrastructure.Consumers;

public class OrderStatusChangedConsumer : IConsumer<OrderStatusChangedEvent>
{
    private readonly NotificationEmailService _email;
    private readonly NotificationSmsService _sms;
    private readonly ILogger<OrderStatusChangedConsumer> _logger;

    public OrderStatusChangedConsumer(NotificationEmailService email, NotificationSmsService sms, ILogger<OrderStatusChangedConsumer> logger)
    {
        _email = email;
        _sms = sms;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderStatusChangedEvent> context)
    {
        var evt = context.Message;
        _logger.LogInformation("Order status changed: {OrderId} -> {Status}", evt.OrderId, evt.Status);

        var body = $"<h2>Order Update</h2><p>Your order <strong>{evt.OrderId}</strong> status: <strong>{evt.Status}</strong></p>";

        if (!string.IsNullOrEmpty(evt.UserEmail))
            await _email.SendAsync(evt.UserEmail, $"Order {evt.Status} - ECommerce", body);

        if (!string.IsNullOrEmpty(evt.UserPhone))
            await _sms.SendWhatsAppAsync(evt.UserPhone, $"📦 Order Update\nOrder: {evt.OrderId}\nStatus: {evt.Status}");
    }
}
