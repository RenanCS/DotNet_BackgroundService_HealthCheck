using Domain.Interfaces.Worker;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Application.Worker
{
    public sealed class WorkerLivenessCheck : IHealthCheck
    {
        private readonly IEnumerable<IWorkerStatus> _workers;

        public WorkerLivenessCheck(IEnumerable<IWorkerStatus> workers)
        {
            _workers = workers;
        }

        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var deadWorkers = _workers.Where(w => !w.IsAlive).Select(w => w.WorkerName).ToList();

            if (deadWorkers.Any())
            {
                var message = $"Critical: Workers are not running: {string.Join(", ", deadWorkers)}";
                return Task.FromResult(HealthCheckResult.Unhealthy(message));
            }

            return Task.FromResult(HealthCheckResult.Healthy("All workers are alive."));
        }
    }
}