using AutoMapper;
using EM.DTO.Dividend;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Dividend
{
    /// <summary>
    /// Automapper configuration
    /// </summary>
    public class ToDividendTransactionDTOProfile : Profile
    {
        /// <summary>
        /// Dividend Transaction to Dividend Transaction DTO
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.Dividends.DividendTransaction, DividendTransactionDTO>();
        }
    }
}