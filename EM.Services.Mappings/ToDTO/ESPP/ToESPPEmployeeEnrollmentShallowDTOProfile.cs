using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPEmployeeEnrollmentShallow to ESPPEmployeeEnrollmentShallowDTO
    /// </summary>
    public class ToESPPEmployeeEnrollmentShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEmployeeEnrollmentShallow, ESPPEmployeeEnrollmentShallowDTO>();
        }
    }
}