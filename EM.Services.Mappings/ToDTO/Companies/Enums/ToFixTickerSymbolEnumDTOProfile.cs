using AutoMapper;
using EM.BusinessLogic.Companies.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Companies.Enums
{
    /// <summary>
    /// FixTickerSymbol to string
    /// </summary>
    public class ToFixTickerSymbolEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FixTickerSymbol, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}