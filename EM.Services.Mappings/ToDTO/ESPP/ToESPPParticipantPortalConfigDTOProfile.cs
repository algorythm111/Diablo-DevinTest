using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPParticipantPortalConfig to ESPPParticipantPortalConfigDTO
    /// </summary>
    public class ToESPPParticipantPortalConfigDTOProfile: Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPParticipantPortalConfig, ESPPParticipantPortalConfigDTO>();
        }
    }
}