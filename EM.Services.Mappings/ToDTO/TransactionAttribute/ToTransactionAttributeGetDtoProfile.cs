using AutoMapper;
using EM.BusinessLogic.TransactionAttribute;
using EM.DTO.TransactionAttribute;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.TransactionAttribute
{
    public class ToTransactionAttributeGetDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransactionAttributeResult, TransactionAttributeGetDto>();
        }
    }
}
