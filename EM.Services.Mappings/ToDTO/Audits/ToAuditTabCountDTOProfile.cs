using AutoMapper;
using EM.BusinessLogic.Audits;
using EM.DTO.Audits;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AuditTabCount, AuditTabCountDTO>();
        }
    }
}