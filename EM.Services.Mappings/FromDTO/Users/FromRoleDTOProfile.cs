using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;

namespace EM.Services.Mappings.FromDTO.Users
{
    /// <summary>
    /// RoleDTO to Role
    /// </summary>
    public class FromRoleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<RoleDTO, Role>();
        }
    }
}