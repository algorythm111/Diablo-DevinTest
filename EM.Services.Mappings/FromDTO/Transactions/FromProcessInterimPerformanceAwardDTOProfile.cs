using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// ProcessInterimPerformanceAwardDTO to ProcessInterimPerformanceAward
    /// </summary>
    public class FromProcessInterimPerformanceAwardDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessInterimPerformanceAwardDTO, ProcessInterimPerformanceAward>();
        }
    }
}