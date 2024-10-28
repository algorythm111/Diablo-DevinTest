using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// <see cref="NotificationTemplate"/> to <see cref="NotificationTemplateDTO"/>
    /// </summary>
    public class ToNotificationTemplateDTOProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationTemplate, NotificationTemplateDTO>();
        }
    }
}
