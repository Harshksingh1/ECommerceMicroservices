using CartService.Application.DTOs;

namespace CartService.Application.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(Guid userId);
    Task<CartDto> AddItemAsync(Guid userId, AddToCartDto dto);
    Task<CartDto> UpdateItemAsync(Guid userId, Guid itemId, UpdateCartItemDto dto);
    Task RemoveItemAsync(Guid userId, Guid itemId);
    Task ClearCartAsync(Guid userId);
}
