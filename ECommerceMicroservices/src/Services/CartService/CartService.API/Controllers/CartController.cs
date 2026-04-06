using CartService.Application.DTOs;
using CartService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;
using System.Security.Claims;

namespace CartService.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _service;
    public CartController(ICartService service) => _service = service;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetCart() =>
        Ok(ApiResponse<CartDto>.Ok(await _service.GetCartAsync(UserId)));

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddToCartDto dto) =>
        Ok(ApiResponse<CartDto>.Ok(await _service.AddItemAsync(UserId, dto), "Item added."));

    [HttpPut("items/{itemId:guid}")]
    public async Task<IActionResult> UpdateItem(Guid itemId, [FromBody] UpdateCartItemDto dto) =>
        Ok(ApiResponse<CartDto>.Ok(await _service.UpdateItemAsync(UserId, itemId, dto)));

    [HttpDelete("items/{itemId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid itemId)
    {
        await _service.RemoveItemAsync(UserId, itemId);
        return Ok(ApiResponse<string>.Ok("Removed", "Item removed."));
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        await _service.ClearCartAsync(UserId);
        return Ok(ApiResponse<string>.Ok("Cleared", "Cart cleared."));
    }
}
