using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// <see cref="SecurityRightsScheduleDTO"/> to <see cref="SecurityRightsSchedule"/>
    /// </summary>
    public class FromSecurityRightsScheduleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityRightsScheduleDTO, SecurityRightsSchedule>()
                .IgnoreAllNonExisting();
        }
    }
}