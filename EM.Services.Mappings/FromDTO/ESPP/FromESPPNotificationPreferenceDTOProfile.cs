using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{   /// <summary>
    /// ESPPNotificationPreferenceDTO to ESPPNotificationPreference
    /// </summary>
    public class FromESPPNotificationPreferenceDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPNotificationPreferenceDTO, ESPPNotificationPreference>();
        }
    }
}