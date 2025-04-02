using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// performanceCycle to performanceCyclePTO
    /// </summary>
    public class ToPerformanceCycleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceCycle, PerformanceCycleDTO>();
        }
    }
}