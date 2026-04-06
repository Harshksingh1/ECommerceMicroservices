using ProductService.Application.DTOs;
using ProductService.Application.Interfaces;
using ProductService.Domain.Entities;
using ProductService.Domain.Interfaces;

namespace ProductService.Infrastructure.Services;

public class ProductServiceImpl : IProductService
{
    private readonly IProductRepository _repo;
    public ProductServiceImpl(IProductRepository repo) => _repo = repo;

    public async Task<IEnumerable<ProductDto>> GetAllAsync(string? category, string? search)
    {
        var products = await _repo.GetAllAsync(category, search);
        return products.Select(Map);
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        var p = await _repo.GetByIdAsync(id);
        return p == null ? null : Map(p);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            Category = dto.Category
        };
        var created = await _repo.AddAsync(product);
        return Map(created);
    }

    public async Task UpdateAsync(Guid id, UpdateProductDto dto)
    {
        var p = await _repo.GetByIdAsync(id) ?? throw new Exception("Product not found.");
        p.Name = dto.Name;
        p.Description = dto.Description;
        p.Price = dto.Price;
        p.StockQuantity = dto.StockQuantity;
        p.Category = dto.Category;
        p.IsActive = dto.IsActive;
        await _repo.UpdateAsync(p);
    }

    public async Task DeleteAsync(Guid id) => await _repo.DeleteAsync(id);

    public async Task<string> UploadImageAsync(Guid id, Stream stream, string fileName)
    {
        var p = await _repo.GetByIdAsync(id) ?? throw new Exception("Product not found.");
        var dir = Path.Combine("wwwroot", "uploads", "products");
        Directory.CreateDirectory(dir);
        var ext = Path.GetExtension(fileName);
        var saved = $"{id}{ext}";
        using var fs = File.Create(Path.Combine(dir, saved));
        await stream.CopyToAsync(fs);
        p.ImageUrl = $"/uploads/products/{saved}";
        await _repo.UpdateAsync(p);
        return p.ImageUrl;
    }

    private static ProductDto Map(Product p) => new()
    {
        Id = p.Id, Name = p.Name, Description = p.Description,
        Price = p.Price, StockQuantity = p.StockQuantity,
        Category = p.Category, ImageUrl = p.ImageUrl, IsActive = p.IsActive
    };
}
