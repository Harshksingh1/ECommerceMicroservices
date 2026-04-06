using CartService.Application.Interfaces;
using CartService.Infrastructure.Data;
using CartService.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CartService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<CartDbContext>(opt =>
            opt.UseSqlServer(config.GetConnectionString("CartDb")));
        services.AddScoped<ICartService, CartServiceImpl>();
        return services;
    }
}
