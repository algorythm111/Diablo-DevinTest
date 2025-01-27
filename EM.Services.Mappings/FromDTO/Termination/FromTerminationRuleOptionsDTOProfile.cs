using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;
using EM.Services.Mappings.FromDTO.Awards;

namespace EM.Services.Mappings.FromDTO.Termination
{
    public class FromTerminationRuleOptionsDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationRuleOptionsDTO, TerminationRuleOptions>();
        }
    }
}