using Microsoft.Extensions.DependencyInjection;
using MiniErp.Application.Services;

namespace MiniErp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<EmployeeService>();
        services.AddScoped<InventoryService>();
        services.AddScoped<AuthService>();
        return services;
    }
}
