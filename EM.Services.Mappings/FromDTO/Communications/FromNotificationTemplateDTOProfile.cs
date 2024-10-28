using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Notifications.Enums;
using EM.DTO.Communications;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using System.Linq;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// <see cref="NotificationTemplateDTO"/> to <see cref="NotificationTemplate"/>
    /// </summary>
    public class FromNotificationTemplateDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationTemplateDTO, NotificationTemplate>()
                .ForMember(dest => dest.Groups, src => src.ResolveUsing(
                    x => x.Groups.Select(g => g.GetValueFromDescription<NotificationGroupCode>()).ToList()));
        }
    }
}