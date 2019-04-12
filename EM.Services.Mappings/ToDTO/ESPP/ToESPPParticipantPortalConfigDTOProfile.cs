using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPParticipantPortalConfig, ESPPParticipantPortalConfigDTO>();
        }
    }
}