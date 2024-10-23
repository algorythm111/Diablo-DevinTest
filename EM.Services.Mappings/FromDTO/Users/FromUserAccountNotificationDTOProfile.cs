using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Users
{
    /// <summary>
    /// User account notification dto profile to User account notification bo
    /// </summary>
    public class FromUserAccountNotificationDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<UserAccountNotificationDTO, UserAccountNotification>().IgnoreAllNonExisting();
        }
    }
}