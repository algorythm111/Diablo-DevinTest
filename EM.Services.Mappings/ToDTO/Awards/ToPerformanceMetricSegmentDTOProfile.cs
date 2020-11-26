using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// PerformanceMetricSegment to PerformanceMetricSegmentDTO
    /// </summary>
    public class ToPerformanceMetricSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceMetricSegment, PerformanceMetricSegmentDTO>().IgnoreAllNonExisting();
        }
    }
}