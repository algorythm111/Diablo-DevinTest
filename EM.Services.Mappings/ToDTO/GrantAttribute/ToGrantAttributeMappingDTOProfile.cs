using AutoMapper;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.GrantAttribute
{
    public class ToGrantAttributeMappingDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            CreateMap<GrantAttributeListValueResult, GrantAttributeListValueDto>();
            CreateMap<GrantAttributeMappingResult, GrantAttributeMappingDto>();            
        }
    }
}
