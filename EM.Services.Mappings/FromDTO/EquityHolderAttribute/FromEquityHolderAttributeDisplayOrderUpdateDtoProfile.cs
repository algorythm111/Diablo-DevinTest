using AutoMapper;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.DTO.EquityHolderAttribute;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.EquityHolderAttribute
{
    public class FromEquityHolderAttributeDisplayOrderUpdateDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderAttributeDisplayOrderUpdateDTO, EquityHolderAttributeDisplayOrderToUpdate>();
        }
    }
}


