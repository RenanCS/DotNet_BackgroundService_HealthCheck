using Domain.Dtos;
using Domain.Interfaces.Worker;
using Domain.Queue;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Application.Worker
{
    public sealed class CityDataBackgroundService : BackgroundService, IWorkerStatus
    {
        private readonly ILogger<CityDataBackgroundService> _logger;
        private IMessageProcessingService<CityDto> _processingService;
        private DateTime _lastSuccessRun = DateTime.UtcNow;
        private bool _isAlive = false;

        public string WorkerName => nameof(CityDataBackgroundService);
        public bool IsAlive => _isAlive;
        public bool IsReady => (DateTime.UtcNow - _lastSuccessRun) < TimeSpan.FromMinutes(1);

        public CityDataBackgroundService(ILogger<CityDataBackgroundService> logger, IMessageProcessingService<CityDto> processingService)
        {
            _logger = logger;
            _processingService = processingService;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _isAlive = true;

                await foreach (var info in _processingService.DequeueMessagesAsync(stoppingToken))
                {
                    if (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }

                    try
                    {
                        Console.WriteLine("Send information to another location");
                        _lastSuccessRun = DateTime.UtcNow;
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Worker service terminated unexpectedly: {ex.Message}");
            }
            finally
            {
                if (!stoppingToken.IsCancellationRequested)
                {
                    _isAlive = false;
                    _logger.LogError("Worker terminated without cancellation request.");
                }
            }

        }

    }
}

