using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.BusinessLogic.InboundLogistics;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    /// <summary>
    /// VestingSchedule Value DTO Profile
    /// </summary>
    public class ToVestingSchedulesObjectDataDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<VestingScheduleObjectData, VestingScheduleObjectDataDTO>()
                .IgnoreAllNonExisting();
        }
    }
}