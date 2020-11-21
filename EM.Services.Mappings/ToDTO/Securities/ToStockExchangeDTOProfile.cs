using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// StockExchange to StockExchangeDTO
    /// </summary>
    public class ToStockExchangeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StockExchange, StockExchangeDTO>();
        }
    }
}