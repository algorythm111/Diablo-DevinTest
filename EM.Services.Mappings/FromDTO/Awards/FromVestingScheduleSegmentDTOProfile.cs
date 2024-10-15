using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// VestingScheduleSegmentDTO to VestingScheduleSegment
    /// </summary>
    public class FromVestingScheduleSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<VestingScheduleSegmentDTO, VestingScheduleSegment>()
                .ForMember(dest => dest.VestFrequency,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapVestFrequency(x.VestFrequency)))
                .IgnoreAllNonExisting();
        }
    }
}