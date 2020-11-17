using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPVolatilityRate, ESPPVolatilityRateDTO>();
        }
    }
}