using AutoMapper;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.GrantAttribute
{
    public class ToGrantAttributeListValueDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantAttributeListValueResult, GrantAttributeListValueDto>();
        }
    }
}
