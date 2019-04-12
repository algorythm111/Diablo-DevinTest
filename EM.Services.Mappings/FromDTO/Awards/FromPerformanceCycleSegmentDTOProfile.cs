using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PerformanceCycleSegmentDTO to PerformanceCycleSegment
    /// </summary>
    public class FromPerformanceCycleSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceCycleSegmentDTO, PerformanceCycleSegment>()
                .Ignore(x=>x.CycleLength)
                .IgnoreAllNonExisting();
        }
    }
}