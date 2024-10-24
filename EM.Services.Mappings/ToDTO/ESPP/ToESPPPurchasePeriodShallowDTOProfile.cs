using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPPurchasePeriodShallow to ESPPPurchasePeriodShallowDTO
    /// </summary>
    public class ToESPPPurchasePeriodShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPurchasePeriodShallow, ESPPPurchasePeriodShallowDTO>();
        }
    }
}