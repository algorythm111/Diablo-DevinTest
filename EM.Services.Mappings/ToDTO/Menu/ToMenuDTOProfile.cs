using AutoMapper;
using EM.BusinessLogic.Menus;
using EM.DTO.Menus;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Menu
{
    /// <summary>
    /// MenuItem to MenuItemDTO
    /// </summary>
    public class ToMenuDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<MenuItem, MenuItemDTO>();
        }
    }
}