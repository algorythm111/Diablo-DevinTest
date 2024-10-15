using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PSSMDTO to PSSM
    /// </summary>
    public class FromPSSMDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PSSMDTO, PSSM>()
                .ForMember(dest => dest.AwardType,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                    .IncludeBase<PerformanceRestrictedAwardDTO, PerformanceRestrictedAward>();
        }
    }
}