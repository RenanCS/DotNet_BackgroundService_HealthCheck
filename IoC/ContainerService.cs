using Application.Worker;
using Domain.Interfaces.Worker;
using IoC.Modules;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IoC
{
    public static class ContainerService
    {
        public static IServiceCollection RegisterContainerService(this IServiceCollection services, IConfigurationManager configuration)
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.AddApplication(configuration);
            services.AddInfra(configuration);
            services.AddServicesHealthCheck();

            services.AddSingleton<IWorkerStatus, CityDataBackgroundService>(
                    sp => (CityDataBackgroundService)sp.GetServices<IHostedService>()
                        .FirstOrDefault(s => s is CityDataBackgroundService)
             );

            return services;
        }

        public static IServiceCollection AddServicesHealthCheck(this IServiceCollection services)
        {
            services.AddHealthChecks()
                    .AddCheck<WorkersHealthCheck>("Workers_Readiness_Check", tags: new[] { "ready" });

            services.AddHealthChecks()
                    .AddCheck<WorkerLivenessCheck>("Workers_Liveness_Check", tags: new[] { "live" });

            return services;
        }
    }
}