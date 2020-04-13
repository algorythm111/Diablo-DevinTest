using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PIUDTO to PIU
    /// </summary>
    public class FromPIUDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PIUDTO, PIU>()
                .ForMember(dest => dest.VestingType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapProfitInterestVestingType(x.VestingType)))
                .IncludeBase<ProfitInterestDTO, ProfitInterest>();
        }
    }
}
