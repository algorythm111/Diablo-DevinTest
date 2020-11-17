using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantNamingRule, GrantNamingRuleDTO>();
        }
    }
}