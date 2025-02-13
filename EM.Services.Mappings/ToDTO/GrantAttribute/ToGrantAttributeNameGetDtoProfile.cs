using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;

namespace EM.Services.Mappings.ToDTO.GrantAttribute
{
    /// <summary>
    /// Maps GrantAttributeNameResult to GrantAttributeNameGetDto
    /// </summary>
    public class ToGrantAttributeNameGetDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantAttributeNameResult, GrantAttributeNameGetDto>();
        }
    }
}
