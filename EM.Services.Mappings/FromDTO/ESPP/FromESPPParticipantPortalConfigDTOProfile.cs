using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPParticipantPortalConfigDTO, ESPPParticipantPortalConfig>();
        }
    }
}