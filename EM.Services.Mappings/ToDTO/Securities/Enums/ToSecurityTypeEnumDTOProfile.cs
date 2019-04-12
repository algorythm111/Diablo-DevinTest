using AutoMapper;
using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Securities.Enums
{
    /// <summary>
    /// SecurityType to string
    /// </summary>
    public class ToSecurityTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}