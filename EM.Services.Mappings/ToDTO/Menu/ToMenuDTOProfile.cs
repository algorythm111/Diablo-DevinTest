using AutoMapper;
using EM.BusinessLogic.Menus;
using EM.DTO.Menus;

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
        protected override void Configure()
        {
            Mapper.CreateMap<MenuItem, MenuItemDTO>();
        }
    }
}