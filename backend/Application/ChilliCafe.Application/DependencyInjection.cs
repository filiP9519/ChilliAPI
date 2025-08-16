using ChilliCafe.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ChilliCafe.Application;

/// <summary>
/// A static class for registering services from the Application project.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register application services
        services.AddScoped<IReservationService, ReservationService>();

        return services;
    }
}