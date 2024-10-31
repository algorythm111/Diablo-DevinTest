using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// CRSUDTO to CRSU
    /// </summary>
    public class FromCRSUDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CRSUDTO, CRSU>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .ForMember(dest => dest.DividendEquivalentType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapDividendEquivalentType(x.DividendEquivalentType)))
                .IncludeBase<RestrictedAwardDTO, RestrictedAward>();
        }
    }
}