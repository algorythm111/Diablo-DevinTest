using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Users
{
    /// <summary>
    /// User Accounts Options to User Accounts options DTO
    /// </summary>
    public class ToUserAccountOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<UserAccountOptions, UserAccountOptionsDTO>()
                .IgnoreAllNonExisting();
        }
    }
}