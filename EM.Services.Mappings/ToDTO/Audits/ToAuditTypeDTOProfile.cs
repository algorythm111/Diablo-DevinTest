using AutoMapper;
using EM.BusinessLogic.Audits;
using EM.DTO.Audits;
using NewRelic.Api.Agent;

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
