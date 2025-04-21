using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;
using EM.Entities.Helpers;

namespace EM.Services.Mappings.FromDTO.Termination
{
    public class FromTerminationRuleDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationRuleDTO, TerminationRule>()
                .ForMember(tr => tr.GracePeriodUnit, 
                    src => src.ResolveUsing(dto => new CommonEnumTranslator().TranslateCommonDateType(dto.GracePeriodUnit)));
        }
    }
}