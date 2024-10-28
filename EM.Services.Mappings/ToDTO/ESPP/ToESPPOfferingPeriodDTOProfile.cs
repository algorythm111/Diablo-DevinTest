using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPOfferingPeriod to ESPPOfferingPeriodDTO
    /// </summary>
    public class ToESPPOfferingPeriodDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPOfferingPeriod, ESPPOfferingPeriodDTO>();
        }
    }
}