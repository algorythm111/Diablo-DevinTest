using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// MarketPriceDTO to MarketPrice
    /// </summary>
    public class FromMarketPriceDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<MarketPriceDTO, MarketPrice>().IgnoreAllNonExisting();
        }
    }
}