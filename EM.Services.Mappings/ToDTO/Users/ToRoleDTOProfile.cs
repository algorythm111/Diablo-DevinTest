using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Users
{
    /// <summary>
    /// Role to RoleDTO
    /// </summary>
    public class ToRoleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Role, RoleDTO>();
        }
    }
}