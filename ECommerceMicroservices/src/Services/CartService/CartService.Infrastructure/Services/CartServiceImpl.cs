using CartService.Application.DTOs;
using CartService.Application.Interfaces;
using CartService.Domain.Entities;
using CartService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CartService.Infrastructure.Services;

public class CartServiceImpl : ICartService
{
    private readonly CartDbContext _db;
    public CartServiceImpl(CartDbContext db) => _db = db;

    public async Task<CartDto> GetCartAsync(Guid userId)
    {
        var cart = await GetOrCreateCartAsync(userId);
        return MapCart(cart);
    }

    public async Task<CartDto> AddItemAsync(Guid userId, AddToCartDto dto)
    {
        var cart = await GetOrCreateCartAsync(userId);
        var existing = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (existing != null)
            existing.Quantity += dto.Quantity;
        else
            cart.Items.Add(new CartItem
            {
                CartId = cart.Id, ProductId = dto.ProductId,
                ProductName = dto.ProductName, UnitPrice = dto.UnitPrice,
                Quantity = dto.Quantity, ImageUrl = dto.ImageUrl
            });
        cart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return MapCart(cart);
    }

    public async Task<CartDto> UpdateItemAsync(Guid userId, Guid itemId, UpdateCartItemDto dto)
    {
        var cart = await GetOrCreateCartAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new Exception("Item not found.");
        if (dto.Quantity <= 0)
            cart.Items.Remove(item);
        else
            item.Quantity = dto.Quantity;
        cart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return MapCart(cart);
    }

    public async Task RemoveItemAsync(Guid userId, Guid itemId)
    {
        var cart = await GetOrCreateCartAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
        if (item != null) { cart.Items.Remove(item); await _db.SaveChangesAsync(); }
    }

    public async Task ClearCartAsync(Guid userId)
    {
        var cart = await GetOrCreateCartAsync(userId);
        cart.Items.Clear();
        await _db.SaveChangesAsync();
    }

    private async Task<Cart> GetOrCreateCartAsync(Guid userId)
    {
        var cart = await _db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            _db.Carts.Add(cart);
            await _db.SaveChangesAsync();
        }
        return cart;
    }

    private static CartDto MapCart(Cart c) => new()
    {
        Id = c.Id, UserId = c.UserId,
        Items = c.Items.Select(i => new CartItemDto
        {
            Id = i.Id, ProductId = i.ProductId, ProductName = i.ProductName,
            UnitPrice = i.UnitPrice, Quantity = i.Quantity, ImageUrl = i.ImageUrl
        }).ToList()
    };
}
