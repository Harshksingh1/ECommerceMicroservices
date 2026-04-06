using Microsoft.EntityFrameworkCore;
using ProductService.Domain.Entities;
using ProductService.Domain.Interfaces;
using ProductService.Infrastructure.Data;

namespace ProductService.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ProductDbContext _db;
    public ProductRepository(ProductDbContext db) => _db = db;

    public async Task<Product?> GetByIdAsync(Guid id) =>
        await _db.Products.FindAsync(id);

    public async Task<IEnumerable<Product>> GetAllAsync(string? category = null, string? search = null)
    {
        var query = _db.Products.Where(p => p.IsActive);
        if (!string.IsNullOrEmpty(category)) query = query.Where(p => p.Category == category);
        if (!string.IsNullOrEmpty(search)) query = query.Where(p => p.Name.Contains(search));
        return await query.ToListAsync();
    }

    public async Task<Product> AddAsync(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        product.UpdatedAt = DateTime.UtcNow;
        _db.Products.Update(product);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p != null) { p.IsActive = false; await _db.SaveChangesAsync(); }
    }

    public async Task<bool> UpdateStockAsync(Guid id, int quantity)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null || p.StockQuantity < quantity) return false;
        p.StockQuantity -= quantity;
        await _db.SaveChangesAsync();
        return true;
    }
}
