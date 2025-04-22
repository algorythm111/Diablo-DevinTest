using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;
using EM.Entities.Helpers;

namespace EM.Services.Mappings.ToDTO.Termination
{
    public class ToTerminationRuleDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationRule, TerminationRuleDTO>()
                .ForMember(tr => tr.GracePeriodUnit,
                    options =>
                    {
                        options.Condition(tr => tr.GracePeriodUnit.HasValue);
                        options.ResolveUsing(tr => CommonEnumTranslator.MapCommonDateType(tr.GracePeriodUnit));
                    });
        }
    }
}