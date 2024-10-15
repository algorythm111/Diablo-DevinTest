using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPPlanReserveDTO to ESPPPlanReserve
    /// </summary>
    public class FromESPPPlanFMVDefinitionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlanFMVDefinitionDTO, ESPPPlanFMVDefinition>()
                .ForMember(dest => dest.FMVType,src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPFMVType(x.FMVType)))
                .ForMember(dest => dest.FMVClosedMarketRule,src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanFmvClosedMarketRule(x.FMVClosedMarketRule)))
                .ForMember(dest => dest.FMVDayRule, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppPlanFmvDayRule(x.FMVDayRule)))
                .IgnoreAllNonExisting();
        }
    }
}