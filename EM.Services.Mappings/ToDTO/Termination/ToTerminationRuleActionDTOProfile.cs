using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;

namespace EM.Services.Mappings.ToDTO.Termination
{
    public class ToTerminationRuleActionDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationRuleAction, TerminationRuleActionDTO>()
                .ForMember(tr => tr.GracePeriodUnit, o => o.Condition(tr => tr.GracePeriodUnit.HasValue))
                .ForMember(tr => tr.OptionExpirationUnit, o => o.Condition(tr => tr.OptionExpirationUnit.HasValue));
        }
    }
}
