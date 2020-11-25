using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// NotificationPreference to NotificationPreferenceDTO
    /// </summary>
    public class ToNotificationPreferenceDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationPreference, NotificationPreferenceDTO>();
        }
    }
}