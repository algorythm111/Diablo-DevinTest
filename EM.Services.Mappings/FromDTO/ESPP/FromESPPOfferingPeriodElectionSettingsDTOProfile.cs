using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPOfferingPeriodElectionSettingsDTO to ESPPOfferingPeriodElectionSettings
    /// </summary>
    public class FromESPPOfferingPeriodElectionSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ElectionSettingsDTO, ElectionSettings>()
                .ForMember(dest => dest.MidcycleDecreases, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanMidCycleDecrease(x.MidcycleDecreases)))
                .ForMember(dest => dest.MidcycleIncreases, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanMidCycleIncrease(x.MidcycleIncreases)))
                .ForMember(dest => dest.MidcycleChanges, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPMidCycleChange(x.MidcycleChanges)))
                .IgnoreAllNonExisting();
        }
    }
}