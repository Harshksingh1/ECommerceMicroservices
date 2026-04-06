using EventBus.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PaymentService.Application.DTOs;
using PaymentService.Application.Interfaces;
using PaymentService.Domain.Entities;
using PaymentService.Infrastructure.Data;
using Stripe;

namespace PaymentService.Infrastructure.Services;

public class PaymentServiceImpl : IPaymentService
{
    private readonly PaymentDbContext _db;
    private readonly IPublishEndpoint _bus;
    private readonly IConfiguration _config;

    public PaymentServiceImpl(PaymentDbContext db, IPublishEndpoint bus, IConfiguration config)
    {
        _db = db;
        _bus = bus;
        _config = config;
        StripeConfiguration.ApiKey = config["Stripe:SecretKey"];
    }

    public async Task<PaymentDto> InitiatePaymentAsync(Guid userId, InitiatePaymentDto dto)
    {
        var payment = new Payment
        {
            OrderId = dto.OrderId, UserId = userId,
            Amount = dto.Amount, Method = dto.Method
        };

        if (dto.Method == "Card" && !string.IsNullOrEmpty(dto.StripeToken))
        {
            try
            {
                var chargeService = new ChargeService();
                var charge = await chargeService.CreateAsync(new ChargeCreateOptions
                {
                    Amount = (long)(dto.Amount * 100),
                    Currency = "inr",
                    Source = dto.StripeToken,
                    Description = $"Order {dto.OrderId}"
                });
                payment.Status = charge.Status == "succeeded" ? PaymentStatus.Success : PaymentStatus.Failed;
                payment.TransactionId = charge.Id;
                payment.GatewayResponse = charge.Status;
            }
            catch (Exception ex)
            {
                payment.Status = PaymentStatus.Failed;
                payment.GatewayResponse = ex.Message;
            }
        }
        else
        {
            // COD or UPI - mark as pending
            payment.Status = PaymentStatus.Pending;
            payment.TransactionId = $"TXN-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        }

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();

        await _bus.Publish(new PaymentProcessedEvent
        {
            OrderId = payment.OrderId, PaymentId = payment.Id,
            IsSuccess = payment.Status == PaymentStatus.Success || payment.Status == PaymentStatus.Pending,
            TransactionId = payment.TransactionId ?? string.Empty
        });

        return MapPayment(payment);
    }

    public async Task<PaymentDto?> GetByOrderIdAsync(Guid orderId)
    {
        var p = await _db.Payments.FirstOrDefaultAsync(x => x.OrderId == orderId);
        return p == null ? null : MapPayment(p);
    }

    public async Task<IEnumerable<PaymentDto>> GetUserPaymentsAsync(Guid userId)
    {
        var payments = await _db.Payments.Where(p => p.UserId == userId).ToListAsync();
        return payments.Select(MapPayment);
    }

    private static PaymentDto MapPayment(Payment p) => new()
    {
        Id = p.Id, OrderId = p.OrderId, Amount = p.Amount,
        Method = p.Method, Status = p.Status,
        TransactionId = p.TransactionId, CreatedAt = p.CreatedAt
    };
}
