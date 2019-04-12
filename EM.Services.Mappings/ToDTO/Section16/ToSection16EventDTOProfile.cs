using AutoMapper;
using EM.BusinessLogic.Section16;
using EM.DTO.Section16;

namespace EM.Services.Mappings.ToDTO.Section16
{
    /// <summary>
    /// Section16Event to Section16EventDTO
    /// </summary>
    public class ToSection16EventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<Section16Event, Section16EventDTO>();
        }
    }
}