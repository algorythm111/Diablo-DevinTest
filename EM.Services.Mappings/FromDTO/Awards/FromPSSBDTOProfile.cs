using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PSSBDTO to PSSB
    /// </summary>
    public class FromPSSBDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PSSBDTO, PSSB>()
                .ForMember(dest => dest.AwardType,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                    .IncludeBase<PerformanceRestrictedAwardDTO, PerformanceRestrictedAward>(); ;
        }
    }
}