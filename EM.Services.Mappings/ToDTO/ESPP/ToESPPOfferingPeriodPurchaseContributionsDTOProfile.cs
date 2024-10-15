using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPOfferingPeriodPurchaseContributionsDTO to ESPPOfferingPeriodPurchaseContributions
    /// </summary>
    public class ToESPPOfferingPeriodPurchaseContributionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPOfferingPeriodPurchaseContributions, ESPPOfferingPeriodPurchaseContributionsDTO>();
        }
    }
}