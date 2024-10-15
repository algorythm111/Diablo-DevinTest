using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPOfferingPeriodPurchaseContributionsDTO to ESPPOfferingPeriodPurchaseContributions
    /// </summary>
    public class FromESPPOfferingPeriodPurchaseContributionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPOfferingPeriodPurchaseContributionsDTO, ESPPOfferingPeriodPurchaseContributions>().
                ForMember(dest => dest.TerminationContributionTreatment,
                    src =>
                        src.ResolveUsing(x => ReverseESPPEnumMapping.MapTerminationContributionTreatment(x.TerminationContributionTreatment)));
        }
    }
}