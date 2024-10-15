using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Services.Mappings.FromDTO.Plans;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// ProfitInterestDTO to ProfitInterest
    /// </summary>
    public class FromProfitInterestDTOProfile : Profile
    {
        /// <summary
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProfitInterestDTO, ProfitInterest>()
                .ForMember(dest => dest.PiuVestingType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuVestingMethod(x.PiuVestingType)))
                .ForMember(dest => dest.PiuDistributionMethod, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuDistributionMethod(x.PiuDistributionMethod)))
                .IncludeBase<RestrictedAwardDTO, RestrictedAward>();
        }
    }
}
