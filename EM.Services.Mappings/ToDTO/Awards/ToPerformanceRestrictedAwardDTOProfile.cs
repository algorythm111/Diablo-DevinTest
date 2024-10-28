using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// PerformanceRestrictedAward to PerformanceRestrictedAwardDTO
    /// </summary>
    public class ToPerformanceRestrictedAwardDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceRestrictedAward, PerformanceRestrictedAwardDTO>();
        }
    }
}