using AutoMapper;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.GrantAttribute
{
    public class FromGrantAttributeUpdateDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantAttributeUpdateDto, GrantAttributeToUpdate>();
        }
    }
}
