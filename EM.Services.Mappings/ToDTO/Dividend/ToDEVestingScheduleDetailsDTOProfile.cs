using AutoMapper;
using EM.BusinessLogic.Dividends;
using EM.DTO.Dividend;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Dividend
{
    /// <summary>
    /// DEVestingScheduleDetails to DEVestingScheduleDetailsDTO
    /// </summary>
    public class ToDEVestingScheduleDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Auto mapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DEUVestingScheduleDetails, DEUVestingScheduleDetailsDTO>();
        }
    }
}