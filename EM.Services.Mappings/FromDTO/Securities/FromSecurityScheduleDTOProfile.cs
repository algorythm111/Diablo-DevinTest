using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// <see cref="SecurityScheduleDTO"/> to <see cref="SecuritySchedule"/>
    /// </summary>
    public class FromSecurityScheduleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityScheduleDTO, SecuritySchedule>()
                .IgnoreAllNonExisting();
        }
    }
}