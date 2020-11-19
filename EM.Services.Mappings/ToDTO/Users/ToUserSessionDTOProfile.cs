using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Users
{
    /// <summary>
    /// UserSession to UserSessionDTO
    /// </summary>
    public class ToUserSessionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<UserSession, UserSessionDTO>().IgnoreAllNonExisting();
        }
    }
}