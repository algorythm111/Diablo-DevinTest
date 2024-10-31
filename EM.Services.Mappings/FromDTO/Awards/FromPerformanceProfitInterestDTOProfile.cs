using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Services.Mappings.FromDTO.Plans;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PerformanceProfitInterestDTO to PerformanceProfitInterest
    /// </summary>
    public class FromPerformanceProfitInterestDTOProfile : Profile
    {
        /// <summary
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceProfitInterestDTO, PerformanceProfitInterest>()
                .ForMember(dest => dest.PiuVestingType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuVestingMethod(x.PiuVestingType)))
                .ForMember(dest => dest.PiuDistributionMethod, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuDistributionMethod(x.PiuDistributionMethod)))
                .IncludeBase<PerformanceRestrictedAwardDTO, PerformanceRestrictedAward>();
        }
    }
}
