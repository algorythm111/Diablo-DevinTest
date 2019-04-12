using AutoMapper;
using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Reports.Enums
{
    /// <summary>
    /// FilterType to string
    /// </summary>
    public class ToFilterTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<FilterType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}