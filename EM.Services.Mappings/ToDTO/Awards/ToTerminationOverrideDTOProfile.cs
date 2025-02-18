using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    public class ToTerminationOverrideDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationOverride, TerminationOverrideDTO>();
        }
    }
}