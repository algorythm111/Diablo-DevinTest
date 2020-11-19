using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Users
{
    /// <summary>
    /// UserSession to UserSessionUIDetailDTO
    /// </summary>
    public class ToUserSessionUIDetailDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<UserSession, UserSessionUIDetailDTO>().IgnoreAllNonExisting();
        }
    }
}