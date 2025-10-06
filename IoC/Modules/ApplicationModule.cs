using Application.Services;
using Domain.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IoC.Modules
{
    public static class ApplicationModule
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfigurationManager configuration)
        {
            services.AddScoped<ICityService, CityService>();
            return services;
        }
    }
}