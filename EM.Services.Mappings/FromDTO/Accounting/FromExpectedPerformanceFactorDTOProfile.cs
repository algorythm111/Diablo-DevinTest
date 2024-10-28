using AutoMapper;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.DTO.Accounting.PerformanceFactors;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// ExpectedPerformanceFactorDTO to ExpectedPerformanceFactor
    /// </summary>
    public class FromExpectedPerformanceFactorDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExpectedPerformanceFactorDTO, ExpectedPerformanceFactor>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapNullableAwardType(x.AwardType)))
                .IgnoreAllNonExisting();
        }
    }
}