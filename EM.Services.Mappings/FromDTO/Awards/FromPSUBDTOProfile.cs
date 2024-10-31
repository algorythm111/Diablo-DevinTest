using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PSUBDTO to PSUB
    /// </summary>
    public class FromPSUBDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PSUBDTO, PSUB>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .ForMember(dest => dest.DividendEquivalentType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapDividendEquivalentType(x.DividendEquivalentType)))
                .IncludeBase<PerformanceRestrictedAwardDTO, PerformanceRestrictedAward>();
        }
    }
}