using CartService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartService.Infrastructure.Data;

public class CartDbContext : DbContext
{
    public CartDbContext(DbContextOptions<CartDbContext> options) : base(options) { }
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("cart");
        builder.Entity<Cart>().HasMany(c => c.Items).WithOne().HasForeignKey(i => i.CartId);
        builder.Entity<CartItem>().Property(i => i.UnitPrice).HasColumnType("decimal(18,2)");
    }
}
