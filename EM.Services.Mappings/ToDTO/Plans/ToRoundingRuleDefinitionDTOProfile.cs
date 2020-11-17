using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using NewRelic.Api.Agent;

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