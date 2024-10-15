using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPPurchasePeriod to ESPPPurchasePeriodDTO
    /// </summary>
    public class ToESPPPurchasePeriodDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPurchasePeriod, ESPPPurchasePeriodDTO>();
        }
    }
}