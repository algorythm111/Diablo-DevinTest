using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// performanceCycleParameterDTO to performanceCycleParameter
    /// </summary>
    public class FromPerformanceCycleParameterDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceCycleParameterDTO, PerformanceCycleParameter>()
                .ForMember(dest => dest.PerformanceAwardType,
                    src =>
                        src.ResolveUsing(
                            x => ReverseAwardEnumMapping.MapPerformanceAwardType(x.PerformanceAwardType)))
                            .IgnoreAllNonExisting();
        }
    }
}