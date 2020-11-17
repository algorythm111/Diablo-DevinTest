using AutoMapper;
using EM.BusinessLogic.Audits;
using EM.DTO.Audits;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Common
{
    /// <summary>
    /// Automapper configuration for AuditJoinInfo
    /// </summary>
    public class FromAuditJoinInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AuditJoinInfoDTO, AuditJoinInfo>();
        }
    }
}