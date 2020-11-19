using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// StockExchangeDTO to StockExchange
    /// </summary>
    public class FromStockExchangeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StockExchangeDTO, StockExchange>();
        }
    }
}