using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// NotificationPreferenceDTO to NotificationPreference
    /// </summary>
    public class FromNotificationPreferenceDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationPreferenceDTO, NotificationPreference>();
        }
    }
}