using AutoMapper;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.GrantAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.GrantAttribute
{
    public class FromGrantAttributeUpdateDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantAttributeUpdateDto, GrantAttributeToUpdate>()
                  .ForMember(dest => dest.DataTypeId, opt => opt.MapFrom(src=> (int)src.DataTypeId));
        }
    }
}
