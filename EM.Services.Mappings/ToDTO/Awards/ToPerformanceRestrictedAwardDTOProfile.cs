using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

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