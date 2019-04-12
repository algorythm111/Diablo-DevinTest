using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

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
        protected override void Configure()
        {
            Mapper.CreateMap<RoundingRuleDefinition, RoundingRuleDefinitionDTO>();
        }
    }
}