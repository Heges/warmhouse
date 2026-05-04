using temperature_api.Application.Interfaces;
using temperature_api.Application.Services;
using temperature_api.Domain.Models;

namespace temperature_api.Di
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddTransient<Location>();
            services.AddTransient<Sensors>();
            services.AddTransient<ITemperatureServices, TemperatureServices>();
            return services;
        }
    }
}
