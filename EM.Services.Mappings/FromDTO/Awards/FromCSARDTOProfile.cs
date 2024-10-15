using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// CSARDTO to CSAR
    /// </summary>
    public class FromCSARDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CSARDTO, CSAR>()
                .ForMember(dest => dest.AwardType,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                    .IncludeBase<StockOptionDTO, StockOption>();
        }
    }
}