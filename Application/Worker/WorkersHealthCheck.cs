using Domain.Interfaces.Worker;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Application.Worker
{
    public sealed class WorkersHealthCheck : IHealthCheck
    {
        private readonly IEnumerable<IWorkerStatus> _workers;

        public WorkersHealthCheck(IEnumerable<IWorkerStatus> workers)
        {
            _workers = workers;
        }

        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var unhealthyWorkers = new List<string>();

            foreach (var worker in _workers)
            {
                if (!worker.IsReady)
                {
                    unhealthyWorkers.Add(worker.WorkerName);
                }
            }

            if (unhealthyWorkers.Any())
            {
                var message = $"Workers with problems: {string.Join(", ", unhealthyWorkers)}";
                return Task.FromResult(HealthCheckResult.Unhealthy(message));
            }

            return Task.FromResult(HealthCheckResult.Healthy("All workers are running normally"));
        }
    }
}
