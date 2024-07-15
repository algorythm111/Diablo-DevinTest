using AutoMapper;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.DTO.EquityHolderAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.EquityHolderAttribute
{
    public class ToEquityHolderAttributeNameGetDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
           Mapper.CreateMap<EquityHolderAttributeNameResult, EquityHolderAttributeNameGetDto>();
        }
    }
}
