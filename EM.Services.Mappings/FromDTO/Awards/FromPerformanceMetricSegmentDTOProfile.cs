using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PerformanceMetricSegmentDTO to PerformanceMetricSegment
    /// </summary>
    public class FromPerformanceMetricSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceMetricSegmentDTO, PerformanceMetricSegment>().IgnoreAllNonExisting();
        }
    }
}