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
                    src => src.ResolveUsing(dto => 
                        dto.GracePeriodUnit.HasValue 
                            ? new CommonEnumTranslator().TranslateCommonDateType(dto.GracePeriodUnit.Value)
                            : null)
                    );
        }
    }
}