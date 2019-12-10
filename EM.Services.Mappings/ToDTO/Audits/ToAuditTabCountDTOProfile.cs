using AutoMapper;
using EM.BusinessLogic.Audits;
using EM.DTO.Audits;

namespace EM.Services.Mappings.ToDTO.Audits
{
    /// <summary>
    /// AuditTabCount to AuditTabCountTO
    /// </summary>
    public class ToAuditTabCountDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<AuditTabCount, AuditTabCountDTO>();
        }
    }
}