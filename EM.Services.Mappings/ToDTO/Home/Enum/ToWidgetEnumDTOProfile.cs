using AutoMapper;
using EM.BusinessLogic.Home.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Home.Enum
{
    /// <summary>
    /// 
    /// </summary>
    public class ToWidgetEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<WidgetEnum, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}