using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// InterimPerformanceAwardDTO to InterimPerformanceAward
    /// </summary>
    public class FromInterimPerformanceAwardDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<InterimPerformanceAwardDTO, InterimPerformanceAward>();
        }
    }
}