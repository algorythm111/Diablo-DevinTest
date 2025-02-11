using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;

namespace EM.Services.Mappings.ToDTO.GrantAttribute
{
    /// <summary>
    /// Maps GrantAttributeValuesMappingResult to GrantAttributeValuesMappingGetDto
    /// </summary>
    public class ToGrantAttributeValuesGetDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantAttributeValuesMappingResult, GrantAttributeValuesMappingGetDto>();
        }
    }
}
