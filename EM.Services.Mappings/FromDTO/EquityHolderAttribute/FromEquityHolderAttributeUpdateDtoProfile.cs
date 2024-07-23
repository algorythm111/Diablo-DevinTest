using AutoMapper;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.DTO.EquityHolderAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.EquityHolderAttribute
{
    public class FromEquityHolderAttributeUpdateDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderAttributeUpdateDTO, EquityHolderAttributeToUpdate>();
        }
    }
}
