using AutoMapper;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.GrantAttribute
{
    public class FromGrantAttributeMappingDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            CreateMap<GrantAttributeListValueDto, GrantAttributeListValueResult>();
            CreateMap<GrantAttributeMappingDto, GrantAttributeMappingResult>();
        }
    }
}
