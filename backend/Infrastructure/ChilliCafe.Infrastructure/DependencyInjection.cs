using ChilliCafe.Application.Interfaces;
using ChilliCafe.Infrastructure.Data;
using ChilliCafe.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;


namespace ChilliCafe.Infrastructure;

/// <summary>
/// A static class for registering services from the Infrastructure project
/// into the application's dependency injection container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Register the DbContext
        services.AddDbContext<ChilliCafeDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
                builder => builder.MigrationsAssembly(typeof(ChilliCafeDbContext).Assembly.FullName)));

        // Register repositories with a scoped lifetime
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ChilliCafeDbContext>());

        return services;
    }
}