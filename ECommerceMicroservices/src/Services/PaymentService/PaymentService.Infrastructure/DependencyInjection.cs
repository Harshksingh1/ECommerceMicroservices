using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentService.Application.Interfaces;
using PaymentService.Infrastructure.Data;
using PaymentService.Infrastructure.Services;

namespace PaymentService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<PaymentDbContext>(opt =>
            opt.UseSqlServer(config.GetConnectionString("PaymentDb")));

        services.AddMassTransit(x =>
        {
            x.UsingInMemory();
        });

        services.AddScoped<IPaymentService, PaymentServiceImpl>();
        return services;
    }
}
