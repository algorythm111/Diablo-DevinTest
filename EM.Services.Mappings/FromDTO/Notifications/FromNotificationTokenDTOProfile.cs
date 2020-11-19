using AutoMapper;
using EM.BusinessLogic.Notifications;
using EM.DTO.Notifications;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Notifications
{
    /// <summary>
    /// From NotificationTokenDTO to NotificationToken
    /// </summary>
    public class FromNotificationTokenDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationTokenDTO, NotificationToken>();
        }
    }
}
