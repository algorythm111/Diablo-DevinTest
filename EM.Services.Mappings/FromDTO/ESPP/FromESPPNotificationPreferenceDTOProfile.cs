using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{   /// <summary>
    /// ESPPNotificationPreferenceDTO to ESPPNotificationPreference
    /// </summary>
    public class FromESPPNotificationPreferenceDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPNotificationPreferenceDTO, ESPPNotificationPreference>();
        }
    }
}