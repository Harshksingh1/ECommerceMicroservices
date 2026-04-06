using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using SharedKernel;
using System.Security.Claims;

namespace OrderService.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    public OrdersController(IOrderService service) => _service = service;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var order = await _service.CreateOrderAsync(UserId, dto);
        return Ok(ApiResponse<OrderDto>.Ok(order, "Order placed successfully."));
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrders()
    {
        var orders = await _service.GetUserOrdersAsync(UserId);
        return Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(orders));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = await _service.GetByIdAsync(id);
        if (order == null) return NotFound(ApiResponse<OrderDto>.Fail("Order not found."));
        return Ok(ApiResponse<OrderDto>.Ok(order));
    }

    [Authorize(Roles = "Admin,StoreManager")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _service.GetAllOrdersAsync();
        return Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(orders));
    }

    [Authorize(Roles = "Admin,StoreManager")]
    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromQuery] string status)
    {
        await _service.UpdateStatusAsync(id, status);
        return Ok(ApiResponse<string>.Ok("Updated", "Status updated."));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await _service.CancelOrderAsync(id, UserId);
        return Ok(ApiResponse<string>.Ok("Cancelled", "Order cancelled."));
    }

    [HttpGet("{id:guid}/invoice")]
    public async Task<IActionResult> DownloadInvoice(Guid id)
    {
        var pdf = await _service.GenerateInvoiceAsync(id);
        return File(pdf, "application/pdf", $"invoice-{id}.pdf");
    }
}
