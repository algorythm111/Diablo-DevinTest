using AutoMapper;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.GrantAttribute
{
    public class FromGrantAttributeDisplayOrderUpdateDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantAttributeDisplayOrderUpdateDTO, GrantAttributeDisplayOrderToUpdate>();
        }
    }
}
