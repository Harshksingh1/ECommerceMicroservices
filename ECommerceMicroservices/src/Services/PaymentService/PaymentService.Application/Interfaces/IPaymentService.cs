using PaymentService.Application.DTOs;

namespace PaymentService.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentDto> InitiatePaymentAsync(Guid userId, InitiatePaymentDto dto);
    Task<PaymentDto?> GetByOrderIdAsync(Guid orderId);
    Task<IEnumerable<PaymentDto>> GetUserPaymentsAsync(Guid userId);
}
