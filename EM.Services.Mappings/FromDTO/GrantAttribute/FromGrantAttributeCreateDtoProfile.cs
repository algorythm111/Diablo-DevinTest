using AutoMapper;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.GrantAttribute
{
    public class FromGrantAttributeCreateDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantAttributeCreateDto, GrantAttributeToCreate>();
        }
    }
}
