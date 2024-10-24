using AutoMapper;
using EM.BusinessLogic.Notifications;
using EM.DTO.Notifications;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Notifications
{
    /// <summary>
    /// From NotificationTokenAttemptResult to NotificationTokenAttemptResultDTO
    /// </summary>
    public class ToNotificationTokenAttemptResultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationTokenAttemptResult, NotificationTokenAttemptResultDTO>();
        }
    }
}
