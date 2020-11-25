using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Taxes
{
    /// <summary>
    /// TaxItemTransactions to TaxItemTransactionsDTO
    /// </summary>
    public class ToTaxItemTransactionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxItemTransaction, TaxItemTransactionsDTO>();
        }
    }
}