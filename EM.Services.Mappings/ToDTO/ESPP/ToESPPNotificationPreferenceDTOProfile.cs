using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPNotificationPreference to ESPPNotificationPreferenceDTO
    /// </summary>
    public class ToESPPNotificationPreferenceDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPNotificationPreference, ESPPNotificationPreferenceDTO>();
        }
    }
}