using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// performanceCycleDTO to performanceCycle
    /// </summary>
    public class FromPerformanceCycleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceCycleDTO, PerformanceCycle>();
        }
    }
}