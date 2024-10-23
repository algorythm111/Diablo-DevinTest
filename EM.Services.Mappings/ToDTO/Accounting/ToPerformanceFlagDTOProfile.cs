using AutoMapper;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.DTO.Accounting.PerformanceFactors;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// PerformanceFlag to PerformanceFlagDTO
    /// </summary>
    public class ToPerformanceFlagDTOProfile : Profile
    {
        /// <summary>
        /// Performance Flag to Performance Flag DTO
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceFlag, PerformanceFlagsDto>();
        }
    }
}