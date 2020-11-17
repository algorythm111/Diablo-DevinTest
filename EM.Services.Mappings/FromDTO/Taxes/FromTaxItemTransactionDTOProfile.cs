using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Taxes
{
    /// <summary>
    /// TaxItemTransactionsDTO to TaxItemTransactions
    /// </summary>
    public class FromTaxItemTransactionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxItemTransactionsDTO, TaxItemTransaction>()
                .IgnoreAllNonExisting();
        }
    }
}