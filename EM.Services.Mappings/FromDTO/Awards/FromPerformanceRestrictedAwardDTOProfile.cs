using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PerformanceRestrictedAwardDTO to PerformanceRestrictedAward
    /// </summary>
    public class FromPerformanceRestrictedAwardDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceRestrictedAwardDTO, PerformanceRestrictedAward>()
                .ForMember(dest => dest.PerformanceAwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapPerformanceAwardType(x.PerformanceAwardType)))
                .IncludeBase<RestrictedAwardDTO, RestrictedAward>()
                .IgnoreAllNonExisting();
        }
    }
}