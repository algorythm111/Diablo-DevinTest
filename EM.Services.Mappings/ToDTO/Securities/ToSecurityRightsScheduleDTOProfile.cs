using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// <see cref="SecurityRightsSchedule"/> to <see cref="SecurityRightsScheduleDTO"/>
    /// </summary>
    public class ToSecurityRightsScheduleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityRightsSchedule, SecurityRightsScheduleDTO>();
        }
    }
}