using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;
using EM.Services.Mappings.FromDTO.Plans;

namespace EM.Services.Mappings.FromDTO.Awards
{
    public class FromTerminationOverrideDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationOverrideDTO, TerminationOverride>()
                .ForMember(dest => dest.AwardType, src => src.Condition(x => !string.IsNullOrEmpty(x.AwardType)))
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .ForMember(dest => dest.TerminationAction, src => src.Condition(x => !string.IsNullOrEmpty(x.TerminationAction)))
                .ForMember(dest => dest.TerminationAction, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapTerminationAction(x.TerminationAction)));
        }
    }
}