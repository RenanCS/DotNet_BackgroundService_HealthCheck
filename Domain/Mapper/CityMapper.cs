using Domain.Dtos;
using Domain.Https;

namespace Domain.Mapper
{
    public static class CityMapper
    {
        public static CityDto ToDto(this CityRequest request)
        {
            return new CityDto
            {
                Address = request.Address,
                Name = request.Name,
                ZipCode = request.ZipCode,
            };
        }
    }
}
