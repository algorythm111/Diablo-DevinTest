using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// RSPDTO to RSP
    /// </summary>
    public class FromRSPDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<RSPDTO, RSP>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .IncludeBase<RestrictedAwardDTO, RestrictedAward>(); ;
        }
    }
}