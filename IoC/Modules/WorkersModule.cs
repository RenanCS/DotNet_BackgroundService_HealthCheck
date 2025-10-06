using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IoC.Modules
{
    public static class WorkersModule
    {
        public static IServiceCollection AddBackgroundService<TService>(this IServiceCollection services) where TService : class, IHostedService
        {
            services.AddSingleton<TService>();
            services.AddHostedService(provider => provider.GetRequiredService<TService>());
            return services;
        }
    }
}
