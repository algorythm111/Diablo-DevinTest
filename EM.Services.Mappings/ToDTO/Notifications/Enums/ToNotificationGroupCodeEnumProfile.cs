using AutoMapper;
using EM.BusinessLogic.Notifications.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Equityholders.Enums
{
    /// <summary>
    /// <see cref="NotificationGroupCode"/> to <see cref="string"/>
    /// </summary>
    public class ToNotificationGroupCodeEnumProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<NotificationGroupCode, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}