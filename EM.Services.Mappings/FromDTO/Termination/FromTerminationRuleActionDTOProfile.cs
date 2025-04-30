using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;
using EM.Entities.Helpers;

namespace EM.Services.Mappings.FromDTO.Termination
{
    public class FromTerminationRuleActionDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationRuleActionDTO, TerminationRuleAction>()
                .ForMember(tr => tr.GracePeriodUnit,
                    options =>
                    {
                        options.Condition(dto => dto.GracePeriodUnit != null);
                        options.ResolveUsing(dto => CommonEnumTranslator.MapCommonDateType(dto.GracePeriodUnit));
                    })
                .ForMember(tr => tr.OptionExpirationUnit,
                    options =>
                    {
                        options.Condition(dto => dto.OptionExpirationUnit != null);
                        options.ResolveUsing(dto => CommonEnumTranslator.MapCommonDateType(dto.OptionExpirationUnit));
                    });
        }
    }
}