using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// GrantNamingRule to GrantNamingRuleDTO
    /// </summary>
    public class ToGrantNamingRuleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<GrantNamingRule, GrantNamingRuleDTO>();
        }
    }
}