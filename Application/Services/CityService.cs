using Domain.Dtos;
using Domain.Https;
using Domain.Interfaces.Services;
using Domain.Mapper;
using Domain.Queue;

namespace Application.Services
{
    public sealed class CityService : ICityService
    {
        private readonly IMessageProcessingService<CityDto> _messageProcessingService;
        public CityService(IMessageProcessingService<CityDto> messageProcessingService)
        {
            _messageProcessingService = messageProcessingService;
        }

        public async Task SaveCityAsync(CityRequest cityRequest, CancellationToken cancellationToken = default)
        {
            CityDto cityDto = cityRequest.ToDto();

            await _messageProcessingService.EnqueueMessageAsync(cityDto, cancellationToken);
        }
    }
}
