using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// NotificationPreference to NotificationPreferenceDTO
    /// </summary>
    public class ToNotificationPreferenceDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationPreference, NotificationPreferenceDTO>();
        }
    }
}