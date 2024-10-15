using AutoMapper;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.DTO.Accounting.PerformanceFactors;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// AnalyticserformanceFactorDTO to AnalyticsPerformanceFactor
    /// </summary>
    public class FromAnalyticsPerformanceFactorDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AnalyticsPerformanceFactorDTO, AnalyticsPerformanceFactor>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapNullableAwardType(x.AwardType)))
                .IgnoreAllNonExisting();
        }
    }
}
