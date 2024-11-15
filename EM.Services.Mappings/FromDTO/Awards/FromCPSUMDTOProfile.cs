using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// CPSUMDTO to CPSUM
    /// </summary>
    public class FromCPSUMDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CPSUMDTO, CPSUM>()
                .ForMember(dest => dest.DividendEquivalentType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapDividendEquivalentType(x.DividendEquivalentType)))
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .IncludeBase<PerformanceRestrictedAwardDTO, PerformanceRestrictedAward>();
        }
    }
}