using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// NotificationDTO to Notification
    /// </summary>
    public class FromNotificationDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationDTO, Notification>();
        }
    }
}