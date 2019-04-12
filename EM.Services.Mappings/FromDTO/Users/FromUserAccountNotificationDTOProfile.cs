using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Users
{
    /// <summary>
    /// User account notification dto profile to User account notification bo
    /// </summary>
    public class FromUserAccountNotificationDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<UserAccountNotificationDTO, UserAccountNotification>().IgnoreAllNonExisting();
        }
    }
}