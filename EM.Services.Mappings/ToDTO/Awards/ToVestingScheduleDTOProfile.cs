using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// VestingSchedule to VestingScheduleDTO
    /// </summary>
    public class ToVestingScheduleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<VestingSchedule, VestingScheduleDTO>();
        }
    }
}