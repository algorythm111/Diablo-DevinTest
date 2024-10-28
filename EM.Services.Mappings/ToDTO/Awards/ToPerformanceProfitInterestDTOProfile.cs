using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// PerformanceProfitInterest to PerformanceProfitInterestDTO
    /// </summary>
    public class ToPerformanceProfitInterestDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceProfitInterest, PerformanceProfitInterestDTO>();
        }
    }
}
