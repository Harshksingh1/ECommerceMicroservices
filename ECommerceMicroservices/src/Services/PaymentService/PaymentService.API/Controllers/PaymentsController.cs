using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.DTOs;
using PaymentService.Application.Interfaces;
using SharedKernel;
using System.Security.Claims;

namespace PaymentService.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;
    public PaymentsController(IPaymentService service) => _service = service;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> InitiatePayment([FromBody] InitiatePaymentDto dto)
    {
        var payment = await _service.InitiatePaymentAsync(UserId, dto);
        return Ok(ApiResponse<PaymentDto>.Ok(payment, "Payment initiated."));
    }

    [HttpGet("order/{orderId:guid}")]
    public async Task<IActionResult> GetByOrder(Guid orderId)
    {
        var payment = await _service.GetByOrderIdAsync(orderId);
        if (payment == null) return NotFound(ApiResponse<PaymentDto>.Fail("Payment not found."));
        return Ok(ApiResponse<PaymentDto>.Ok(payment));
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyPayments()
    {
        var payments = await _service.GetUserPaymentsAsync(UserId);
        return Ok(ApiResponse<IEnumerable<PaymentDto>>.Ok(payments));
    }
}
