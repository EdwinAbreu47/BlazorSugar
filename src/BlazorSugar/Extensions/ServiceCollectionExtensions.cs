using BlazorSugar.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorSugar.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers BlazorSugar core services, including theme management.
    /// </summary>
    public static IServiceCollection AddBlazorSugar(this IServiceCollection services)
    {
        services.AddScoped<ISugarThemeService, SugarThemeService>();
        services.AddScoped<ISugarToastService, SugarToastService>();
        return services;
    }
}
