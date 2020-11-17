using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPParticipantPortalConfigDTO to ESPPParticipantPortalConfig
    /// </summary>
    public class FromESPPParticipantPortalConfigDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPParticipantPortalConfigDTO, ESPPParticipantPortalConfig>();
        }
    }
}