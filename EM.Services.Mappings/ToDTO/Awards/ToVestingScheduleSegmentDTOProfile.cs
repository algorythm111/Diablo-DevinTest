using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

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
        protected override void Configure()
        {
            Mapper.CreateMap<VestingScheduleSegment, VestingScheduleSegmentDTO>();
        }
    }
}