using AutoMapper;
using EM.BusinessLogic.Companies.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Companies.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public class ToDateFormatEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<DateFormatEnum, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}