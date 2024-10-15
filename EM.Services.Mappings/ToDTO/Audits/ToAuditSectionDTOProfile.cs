using AutoMapper;
using EM.BusinessLogic.Audits;
using EM.DTO.Audits;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Audits
{
    /// <summary>
    /// AuditSection to AuditSectionDTO
    /// </summary>
    public class ToAuditSectionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AuditSection, AuditSectionDTO>();
        }
    }
}
