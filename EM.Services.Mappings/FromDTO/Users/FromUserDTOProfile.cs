using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;

namespace EM.Services.Mappings.FromDTO.Users
{
    /// <summary>
    /// UserDTO to User
    /// </summary>
    public class FromUserDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<UserDTO, User>();
        }
    }
}