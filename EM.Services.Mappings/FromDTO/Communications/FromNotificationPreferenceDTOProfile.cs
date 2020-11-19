using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// NotificationPreferenceDTO to NotificationPreference
    /// </summary>
    public class FromNotificationPreferenceDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationPreferenceDTO, NotificationPreference>();
        }
    }
}