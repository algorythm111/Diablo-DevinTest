using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// VestingScheduleSegment to VestingScheduleSegmentDTO
    /// </summary>
    public class ToVestingScheduleSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<VestingScheduleSegment, VestingScheduleSegmentDTO>();
        }
    }
}