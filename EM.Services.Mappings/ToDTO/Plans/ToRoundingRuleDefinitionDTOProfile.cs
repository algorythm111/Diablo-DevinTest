using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// RoundingRuleDefinition to RoundingRuleDefinitionDTO
    /// </summary>
    public class ToRoundingRuleDefinitionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RoundingRuleDefinition, RoundingRuleDefinitionDTO>();
        }
    }
}