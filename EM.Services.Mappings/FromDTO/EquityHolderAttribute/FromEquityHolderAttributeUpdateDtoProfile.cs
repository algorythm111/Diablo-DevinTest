using AutoMapper;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.DTO.EquityHolderAttribute;
using Datadog.Trace.Annotations;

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
