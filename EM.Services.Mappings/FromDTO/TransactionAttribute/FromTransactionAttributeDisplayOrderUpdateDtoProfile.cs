using AutoMapper;
using EM.BusinessLogic.TransactionAttribute;
using EM.DTO.TransactionAttribute;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.TransactionAttribute
{
    public class FromTransactionAttributeDisplayOrderUpdateDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransactionAttributeDisplayOrderUpdateDTO, TransactionAttributeDisplayOrderToUpdate>();
        }
    }
}
