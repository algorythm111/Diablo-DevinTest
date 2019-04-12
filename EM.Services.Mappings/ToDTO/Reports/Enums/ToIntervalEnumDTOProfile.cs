using AutoMapper;
using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Reports.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public class ToIntervalEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<Interval, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}