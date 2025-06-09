using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;

namespace EM.Services.Mappings.FromDTO.Termination
{
    public class FromTerminationRuleActionDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationRuleActionDTO, TerminationRuleAction>()
                .ForMember(tr => tr.GracePeriodUnit, o => o.Condition(dto => !string.IsNullOrEmpty(dto.GracePeriodUnit)))
                .ForMember(tr => tr.OptionExpirationUnit, o => o.Condition(dto => !string.IsNullOrEmpty(dto.OptionExpirationUnit)));
        }
    }
}