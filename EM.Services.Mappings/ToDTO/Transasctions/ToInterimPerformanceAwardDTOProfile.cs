using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// InterimPerformanceAward to InterimPerformanceAwardDTO
    /// </summary>
    public class ToInterimPerformanceAwardDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<InterimPerformanceAward, InterimPerformanceAwardDTO>();
        }
    }
}