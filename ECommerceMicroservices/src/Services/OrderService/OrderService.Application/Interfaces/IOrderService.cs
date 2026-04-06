using OrderService.Application.DTOs;

namespace OrderService.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(Guid userId, CreateOrderDto dto);
    Task<IEnumerable<OrderDto>> GetUserOrdersAsync(Guid userId);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
    Task<OrderDto?> GetByIdAsync(Guid id);
    Task UpdateStatusAsync(Guid id, string status);
    Task CancelOrderAsync(Guid id, Guid userId);
    Task<byte[]> GenerateInvoiceAsync(Guid orderId);
}
