using Application.Worker;
using Domain.Queue;
using Infra.Queue;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IoC.Modules
{
    public static class InfraModule
    {
        public static IServiceCollection AddInfra(this IServiceCollection services, IConfigurationManager configuration)
        {
            services.AddSingleton(typeof(IMessageProcessingService<>), typeof(MessageProcessingService<>));

            services.AddHostedService<CityDataBackgroundService>();

            return services;
        }
    }
}