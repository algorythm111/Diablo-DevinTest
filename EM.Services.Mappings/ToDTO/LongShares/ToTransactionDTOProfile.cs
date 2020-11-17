using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Transaction, TransactionDTO>();
        }
    }

}
