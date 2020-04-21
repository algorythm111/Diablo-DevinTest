using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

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
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceProfitInterestDTO, PerformanceProfitInterest>()
                .ForMember(dest => dest.VestingType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapProfitInterestVestingType(x.VestingType)))
                .ForMember(dest => dest.DistributionMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapProfitInterestDistributionType(x.DistributionMethod)))
                .IncludeBase<PerformanceRestrictedAwardDTO, PerformanceRestrictedAward>();
        }
    }
}
