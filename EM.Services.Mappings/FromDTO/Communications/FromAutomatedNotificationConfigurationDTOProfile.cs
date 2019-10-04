using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// AutomatedNotificationConfigDTO to AutomatedNotificationConfiguration
    /// </summary>
    public class FromAutomatedNotificationConfigurationDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<AutomatedNotificationDTO, NotificationConfiguration>();
            Mapper.CreateMap<AutomatedNotificationConfigDTO, AutomatedNotificationConfiguration>();
        }
    }
}
