using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PPIUDTO to PPIU
    /// </summary>
    public class FromPPIUDTOProfile : Profile
    {
        /// <summary
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PPIUDTO, PPIU>()
                .ForMember(dest => dest.VestingType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapProfitInterestVestingType(x.VestingType)))
                .IncludeBase<PerformanceProfitInterestDTO, PerformanceProfitInterest>();
        }
    }
}
