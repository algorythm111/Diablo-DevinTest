using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// ProcessInterimPerformanceAward to ProcessInterimPerformanceAwardDTO
    /// </summary>
    public class ToProcessInterimPerformanceAwardDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessInterimPerformanceAward, ProcessInterimPerformanceAwardDTO>();
        }
    }
}