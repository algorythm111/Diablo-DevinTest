using AutoMapper;
using EM.BusinessLogic.Audits;
using EM.DTO.Audits;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Audits
{
    /// <summary>
    /// AuditNode to AuditNodeDTO
    /// </summary>
    public class ToAuditNodeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AuditNode, AuditNodeDTO>();
        }
    }
}
