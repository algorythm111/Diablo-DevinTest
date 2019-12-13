using AutoMapper;
using EM.BusinessLogic.Audits;
using EM.DTO.Audits;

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
        protected override void Configure()
        {
            Mapper.CreateMap<AuditSection, AuditSectionDTO>();
        }
    }
}
