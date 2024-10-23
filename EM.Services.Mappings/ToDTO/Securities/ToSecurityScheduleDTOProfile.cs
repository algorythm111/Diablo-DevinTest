using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// <see cref="SecuritySchedule"/> to <see cref="SecurityScheduleDTO"/>
    /// </summary>
    public class ToSecurityScheduleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SecuritySchedule, SecurityScheduleDTO>();
        }
    }
}