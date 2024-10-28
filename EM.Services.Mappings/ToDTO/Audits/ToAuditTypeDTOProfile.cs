using AutoMapper;
using EM.BusinessLogic.Audits;
using EM.DTO.Audits;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Audits
{
    /// <summary>
    /// AuditType to AuditTypeDTO
    /// </summary>
    public class ToAuditTypeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AuditType, AuditTypeDTO>();
        }
    }
}
