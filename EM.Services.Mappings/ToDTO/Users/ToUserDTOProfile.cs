using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Users
{
    /// <summary>
    /// User to UserDTO
    /// </summary>
    public class ToUserDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<User, UserDTO>();
        }
    }
}