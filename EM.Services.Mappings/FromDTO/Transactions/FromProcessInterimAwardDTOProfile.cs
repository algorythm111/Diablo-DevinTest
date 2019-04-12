using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// ProcessInterimAwardDTO to ProcessInterimAward
    /// </summary>
    public class FromProcessInterimAwardDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessInterimAwardDTO, ProcessInterimAward>();
        }
    }
}