using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;

namespace EM.Services.Mappings.ToDTO.Termination
{
    public class ToTerminationRuleOptionsDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationRuleOptions, TerminationRuleOptionsDTO>();
        }
    }
}