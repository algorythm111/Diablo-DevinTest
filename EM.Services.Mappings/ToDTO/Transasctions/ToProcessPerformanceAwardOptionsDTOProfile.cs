using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// ProcessPerformanceAwardOptions to ProcessPerformanceAwardOptionsDTO
    /// </summary>
    public class ToProcessPerformanceAwardOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessPerformanceAwardOptions, ProcessPerformanceAwardOptionsDTO>();
        }
    }
}