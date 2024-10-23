using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using EM.Services.Mappings.FromDTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// GrantNamingRuleDTO to GrantNamingRule
    /// </summary>
    public class FromGrantNamingRuleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantNamingRuleDTO, GrantNamingRule>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)));
        }
    }
}