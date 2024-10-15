using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPOfferingPeriodShallow to ESPPOfferingPeriodShallowDTO
    /// </summary>
    public class ToESPPOfferingPeriodShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPOfferingPeriodShallow, ESPPOfferingPeriodShallowDTO>();
        }
    }
}