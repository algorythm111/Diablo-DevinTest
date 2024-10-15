using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// GrantDateMarketPriceType to string
    /// </summary>
    public class ToGrantDateMarketPriceTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantDateMarketPriceType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}