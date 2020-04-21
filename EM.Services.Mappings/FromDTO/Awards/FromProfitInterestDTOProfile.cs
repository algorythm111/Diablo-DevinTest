using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Services.Mappings.FromDTO.Plans;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ProfitInterestDTO, ProfitInterest>()
                .ForMember(dest => dest.VestingType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuVestingMethod(x.VestingType)))
                .ForMember(dest => dest.DistributionMethod, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuDistributionMethod(x.DistributionMethod)))
                .IncludeBase<RestrictedAwardDTO, RestrictedAward>();
        }
    }
}
