using AutoMapper;
using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Reports.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public class ToStateEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<State, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}