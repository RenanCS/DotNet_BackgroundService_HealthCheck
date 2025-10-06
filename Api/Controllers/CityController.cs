using Domain.Https;
using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CityController : ControllerBase
    {
        private readonly ICityService _cityService;
        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }

        [HttpPost("SaveCity")]
        public async Task<IActionResult> SaveCity(CityRequest cityRequest, CancellationToken cancellationToken = default)
        {
            await _cityService.SaveCityAsync(cityRequest, cancellationToken);

            return Ok();
        }

    }
}
