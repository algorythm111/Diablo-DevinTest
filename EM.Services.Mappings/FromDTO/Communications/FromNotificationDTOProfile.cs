using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// NotificationDTO to Notification
    /// </summary>
    public class FromNotificationDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationDTO, Notification>();
        }
    }
}