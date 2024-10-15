using AutoMapper;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.DTO.Accounting.PerformanceFactors;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// PerformanceFlagDTO to Performance Flag
    /// </summary>
    public class FromPerformanceFlagDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceFlagsDto, PerformanceFlag>()
                .ForMember(dest => dest.AwardType,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapNullableAwardType(x.AwardType)))
                .ForMember(dest => dest.Flag,
                    src => src.ResolveUsing(x => ReverseAccountingEnumMapping.MapPerformanceFlagType(x.Flag)))
                    .IgnoreAllNonExisting();
        }
    }
}