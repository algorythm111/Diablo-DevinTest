using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// ProcessInterimSelectedAwardDTO to ProcessInterimSelectedAward
    /// </summary>
    public class FromProcessInterimSelectedAwardProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessInterimSelectedAwardDTO, ProcessInterimSelectedAward>();
        }
    }
}