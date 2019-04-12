using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// ProcessSelectedRsAwardDTO to ProcessSelectedRsAward
    /// </summary>
    public class FromProcessSelectedRsAwardProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessSelectedRsAwardDTO, ProcessSelectedRsAward>();
        }
    }
}