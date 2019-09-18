using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    /// <summary>
    /// Transaction to TransactionDTO
    /// </summary>
    public class ToTransactionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<Transaction, TransactionDTO>();
        }
    }

}
