using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessSelectedRsAwardDTO, ProcessSelectedRsAward>();
        }
    }
}