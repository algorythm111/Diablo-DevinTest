using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPForfeitureOptions to ESPPForfeitureOptionsDTO
    /// </summary>
    public class ToESPPVolatilityRateOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPVolatilityRateOptions, ESPPVolatilityRateOptionsDTO>();
        }
    }
}