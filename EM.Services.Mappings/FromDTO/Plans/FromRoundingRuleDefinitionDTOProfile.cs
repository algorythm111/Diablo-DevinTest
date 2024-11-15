using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// RoundingRuleDefinitionDTO to RoundingRuleDefinition
    /// </summary>
    public class FromRoundingRuleDefinitionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RoundingRuleDefinitionDTO, RoundingRuleDefinition>()
                .ForMember(dest => dest.RoundingRule, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingRule(x.RoundingRule,x.DisplayName)))
                .ForMember(dest => dest.RoundingCategory, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingCategory(x.RoundingCategory)))
                .ForMember(dest => dest.RoundingResidualTreatment, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingResidualTreatment(x.RoundingResidualTreatment, x.DisplayName)));
        }
    }
}