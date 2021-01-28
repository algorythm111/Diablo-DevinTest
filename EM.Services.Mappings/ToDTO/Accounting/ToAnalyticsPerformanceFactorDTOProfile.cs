using AutoMapper;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.DTO.Accounting.PerformanceFactors;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// AnalyticsPerformanceFactor to AnalyticsPerformanceFactorDTO
    /// </summary>
    public class ToAnalyticsPerformanceFactorDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AnalyticsPerformanceFactor, AnalyticsPerformanceFactorDTO>();
        }
    }
}
