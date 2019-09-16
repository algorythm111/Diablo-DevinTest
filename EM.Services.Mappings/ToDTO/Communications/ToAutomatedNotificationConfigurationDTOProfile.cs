using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
