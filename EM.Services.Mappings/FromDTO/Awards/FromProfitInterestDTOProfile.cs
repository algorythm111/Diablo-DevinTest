using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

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
                .ForMember(dest => dest.VestingType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapProfitInterestVestingType(x.VestingType)))
                .ForMember(dest => dest.DistributionMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapProfitInterestDistributionType(x.DistributionMethod)))
                .IncludeBase<RestrictedAwardDTO, RestrictedAward>();
        }
    }
}
