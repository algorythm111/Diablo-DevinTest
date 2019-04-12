using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// PerformanceCycleSegment to PerformanceCycleSegmentDTO
    /// </summary>
    public class ToPerformanceCycleSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceCycleSegment, PerformanceCycleSegmentDTO>().IgnoreAllNonExisting();
        }
    }
}