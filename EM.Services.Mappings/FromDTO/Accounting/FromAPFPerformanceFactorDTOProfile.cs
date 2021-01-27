using AutoMapper;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.DTO.Accounting.PerformanceFactors;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// APFPerformanceFactorDTO to APFPerformanceFactor
    /// </summary>
    public class FromAPFPerformanceFactorDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<APFPerformanceFactorDTO, APFPerformanceFactor>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapNullableAwardType(x.AwardType)))
                .IgnoreAllNonExisting();
        }
    }
}
