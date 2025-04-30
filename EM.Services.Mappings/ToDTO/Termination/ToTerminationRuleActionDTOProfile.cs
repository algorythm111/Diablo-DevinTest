using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;
using EM.Entities.Helpers;

namespace EM.Services.Mappings.ToDTO.Termination
{
    public class ToTerminationRuleActionDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationRuleAction, TerminationRuleActionDTO>()
                .ForMember(tr => tr.GracePeriodUnit,
                    options =>
                    {
                        options.Condition(tr => tr.GracePeriodUnit.HasValue);
                        options.ResolveUsing(tr => CommonEnumTranslator.MapCommonDateType(tr.GracePeriodUnit));
                    })
                .ForMember(tr => tr.OptionExpirationUnit,
                    options =>
                    {
                        options.Condition(tr => tr.OptionExpirationUnit.HasValue);
                        options.ResolveUsing(tr => CommonEnumTranslator.MapCommonDateType(tr.OptionExpirationUnit));
                    });
        }
    }
}