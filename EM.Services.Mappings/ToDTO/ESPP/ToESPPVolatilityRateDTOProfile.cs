using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPVolatilityRate to ESPPVolatilityRateDTO
    /// </summary>
    public class ToESPPVolatilityRateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPVolatilityRate, ESPPVolatilityRateDTO>();
        }
    }
}