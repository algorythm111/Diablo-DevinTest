using AutoMapper;
using EM.BusinessLogic.Menus;
using EM.DTO.Menus;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Menu
{
    /// <summary>
    /// MenuSearchResult to MenuSearchResultDTO
    /// </summary>
    public class ToMenuSearchResultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<MenuSearchResult, MenuSearchResultDTO>();
        }
    }
}