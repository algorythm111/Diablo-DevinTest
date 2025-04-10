using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// performanceMetricDTO to performanceMetric
    /// </summary>
    public class FromPerformanceMetricDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceMetricDTO, PerformanceMetric>();
        }
    }
}