using AutoMapper;
using EM.BusinessLogic.Dividends;
using EM.DTO.Dividend;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Dividend
{
    /// <summary>
    /// DEUVestingScheduleDetailsDTO to DEUVestingScheduleDetails
    /// </summary>
    public class FromDEUVestingScheduleDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DEUVestingScheduleDetailsDTO, DEUVestingScheduleDetails>();
        }
    }
}