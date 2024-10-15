using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    /// <summary>
    /// VestingSchedule Value DTO Profile
    /// </summary>
    public class ToVestingSchedulesObjectDataDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<VestingScheduleObjectData, VestingScheduleObjectDataDTO>()
                .IgnoreAllNonExisting();
        }
    }
}