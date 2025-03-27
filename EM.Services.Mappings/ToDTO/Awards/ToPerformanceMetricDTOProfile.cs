using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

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