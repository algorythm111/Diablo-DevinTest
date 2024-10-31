using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// Notification to NotificationDTO
    /// </summary>
    public class ToNotificationDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Notification, NotificationDTO>();
        }
    }
}