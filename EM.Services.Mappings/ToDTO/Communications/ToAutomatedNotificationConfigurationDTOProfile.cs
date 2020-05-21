using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.ToDTO.Communications
{
    public class ToAutomatedNotificationConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationConfiguration, AutomatedNotificationDTO>();
            Mapper.CreateMap<AutomatedNotificationConfiguration, AutomatedNotificationConfigDTO>();
        }
    }
}