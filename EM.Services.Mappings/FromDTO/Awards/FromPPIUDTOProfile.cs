using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PPIUDTO to PPIU
    /// </summary>
    public class FromPPIUDTOProfile : Profile
    {
        /// <summary
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PPIUDTO, PPIU>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .IncludeBase<PerformanceProfitInterestDTO, PerformanceProfitInterest>();
        }
    }
}
