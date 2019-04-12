using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// PerformanceAwardType to string
    /// </summary>
    public class ToPerformanceAwardTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceAwardType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}