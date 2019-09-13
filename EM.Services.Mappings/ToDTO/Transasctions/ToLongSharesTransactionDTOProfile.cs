using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<LongSharesTransaction, LongSharesTransactionDTO>();
        }
    }
}