using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// performanceMetric to performanceMetricPTO
    /// </summary>
    public class ToPerformanceMetricDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceMetric, PerformanceMetricDTO>()
                .ForMember(dest => dest.Metric,
                           opt => opt.MapFrom(src => src.MetricNumber + " - " + src.MetricName));
        }
    }
}