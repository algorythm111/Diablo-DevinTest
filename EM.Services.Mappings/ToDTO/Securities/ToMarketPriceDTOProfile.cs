using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// MarketPrice to MarketPriceDTO
    /// </summary>
    public class ToMarketPriceDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<MarketPrice, MarketPriceDTO>();
        }
    }
}