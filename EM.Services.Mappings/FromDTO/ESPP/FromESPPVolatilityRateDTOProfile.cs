using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPVolatilityRateDTO to ESPPVolatilityRate
    /// </summary>
    public class FromESPPVolatilityRateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPVolatilityRateDTO, ESPPVolatilityRate>();
        }
    }
}