using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Services.Mappings.FromDTO.Plans;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// ISODTO to ISO
    /// </summary>
    public class FromISODTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ISODTO, ISO>()
                .ForMember(dest => dest.AwardType,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .IncludeBase<StockOptionDTO, StockOption>();

        }
    }
}