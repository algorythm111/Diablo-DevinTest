using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// LongSharesTransaction to LongSharesTransactionDTO
    /// </summary>
    public class ToLongSharesTransactionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LongSharesTransaction, LongSharesTransactionDTO>()
                .ForMember(
                    d => d.transactiontype,
                    o => o.ResolveUsing(src =>
                    {
                        return src.transactiontype.HasValue ?
                            src.transactiontype.Value.GetDescription() :
                            null;
                    }));
        }
    }
}