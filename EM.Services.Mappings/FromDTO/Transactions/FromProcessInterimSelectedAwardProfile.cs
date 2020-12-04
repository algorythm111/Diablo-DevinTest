using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessInterimSelectedAwardDTO, ProcessInterimSelectedAward>();
        }
    }
}