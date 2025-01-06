using AutoMapper;
using EM.BusinessLogic.Dividends;
using EM.DTO.Dividend;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Dividend
{
    /// <summary>
    /// DEUTransferVestingScheduleDTO to DEUTransferVestingSchedule
    /// </summary>
    public class FromDEUTransferVestingScheduleDTOProfile : Profile
    {
        // <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DEUTransferVestingScheduleDTO, DEUTransferVestingSchedule>();
        }
    }
}