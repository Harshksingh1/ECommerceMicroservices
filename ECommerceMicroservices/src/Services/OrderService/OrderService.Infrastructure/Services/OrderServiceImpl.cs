using EventBus.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Domain.Entities;
using OrderService.Infrastructure.Data;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace OrderService.Infrastructure.Services;

public class OrderServiceImpl : IOrderService
{
    private readonly OrderDbContext _db;
    private readonly IPublishEndpoint _bus;

    public OrderServiceImpl(OrderDbContext db, IPublishEndpoint bus)
    {
        _db = db;
        _bus = bus;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<OrderDto> CreateOrderAsync(Guid userId, CreateOrderDto dto)
    {
        var order = new Order
        {
            UserId = userId,
            UserEmail = dto.UserEmail,
            UserPhone = dto.UserPhone,
            PaymentMethod = dto.PaymentMethod,
            BillingAddress = dto.BillingAddress,
            TrackingId = $"TRK-{Guid.NewGuid().ToString()[..8].ToUpper()}",
            Items = dto.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId, ProductName = i.ProductName,
                UnitPrice = i.UnitPrice, Quantity = i.Quantity
            }).ToList()
        };
        order.TotalAmount = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        await _bus.Publish(new OrderCreatedEvent
        {
            OrderId = order.Id, UserId = userId,
            TotalAmount = order.TotalAmount,
            UserEmail = dto.UserEmail, UserPhone = dto.UserPhone
        });

        return MapOrder(order);
    }

    public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(Guid userId)
    {
        var orders = await _db.Orders.Include(o => o.Items)
            .Where(o => o.UserId == userId).OrderByDescending(o => o.CreatedAt).ToListAsync();
        return orders.Select(MapOrder);
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _db.Orders.Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt).ToListAsync();
        return orders.Select(MapOrder);
    }

    public async Task<OrderDto?> GetByIdAsync(Guid id)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        return order == null ? null : MapOrder(order);
    }

    public async Task UpdateStatusAsync(Guid id, string status)
    {
        var order = await _db.Orders.FindAsync(id) ?? throw new Exception("Order not found.");
        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _bus.Publish(new OrderStatusChangedEvent
        {
            OrderId = order.Id, Status = status,
            UserEmail = order.UserEmail, UserPhone = order.UserPhone
        });
    }

    public async Task CancelOrderAsync(Guid id, Guid userId)
    {
        var order = await _db.Orders.FindAsync(id) ?? throw new Exception("Order not found.");
        if (order.UserId != userId) throw new Exception("Unauthorized.");
        if (order.Status == OrderStatus.Delivered) throw new Exception("Cannot cancel delivered order.");
        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<byte[]> GenerateInvoiceAsync(Guid orderId)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new Exception("Order not found.");

        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.Content().Column(col =>
                {
                    col.Item().Text("INVOICE").FontSize(24).Bold().AlignCenter();
                    col.Item().Text($"Order ID: {order.Id}").FontSize(10);
                    col.Item().Text($"Tracking: {order.TrackingId}").FontSize(10);
                    col.Item().Text($"Date: {order.CreatedAt:dd MMM yyyy}").FontSize(10);
                    col.Item().Text($"Status: {order.Status}").FontSize(10);
                    col.Item().Text($"Billing: {order.BillingAddress}").FontSize(10);
                    col.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(c => { c.RelativeColumn(3); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); });
                        table.Header(h =>
                        {
                            h.Cell().Text("Product").Bold();
                            h.Cell().Text("Qty").Bold();
                            h.Cell().Text("Price").Bold();
                            h.Cell().Text("Total").Bold();
                        });
                        foreach (var item in order.Items)
                        {
                            table.Cell().Text(item.ProductName);
                            table.Cell().Text(item.Quantity.ToString());
                            table.Cell().Text($"₹{item.UnitPrice:F2}");
                            table.Cell().Text($"₹{item.UnitPrice * item.Quantity:F2}");
                        }
                    });
                    col.Item().PaddingTop(10).AlignRight()
                        .Text($"TOTAL: ₹{order.TotalAmount:F2}").FontSize(14).Bold();
                });
            });
        });

        return pdf.GeneratePdf();
    }

    private static OrderDto MapOrder(Order o) => new()
    {
        Id = o.Id, UserId = o.UserId, TotalAmount = o.TotalAmount,
        Status = o.Status, PaymentMethod = o.PaymentMethod,
        TrackingId = o.TrackingId, BillingAddress = o.BillingAddress,
        CreatedAt = o.CreatedAt,
        Items = o.Items.Select(i => new OrderItemDto
        {
            ProductId = i.ProductId, ProductName = i.ProductName,
            UnitPrice = i.UnitPrice, Quantity = i.Quantity
        }).ToList()
    };
}
