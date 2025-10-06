using Domain.Https;

namespace Domain.Interfaces.Services
{
    public interface ICityService
    {
        Task SaveCityAsync(CityRequest cityRequest, CancellationToken cancellationToken = default);
    }
}
