using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// AutomatedNotificationConfigDTO to AutomatedNotificationConfiguration
    /// </summary>
    public class FromAutomatedNotificationConfigurationDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AutomatedNotificationDTO, NotificationConfiguration>();
            Mapper.CreateMap<AutomatedNotificationConfigDTO, AutomatedNotificationConfiguration>();
        }
    }
}
