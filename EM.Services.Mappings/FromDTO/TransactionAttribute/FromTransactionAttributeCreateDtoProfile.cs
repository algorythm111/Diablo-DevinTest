using AutoMapper;
using EM.BusinessLogic.TransactionAttribute;
using EM.DTO.TransactionAttribute;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.TransactionAttribute
{
    public class FromTransactionAttributeCreateDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransactionAttributeCreateDto, TransactionAttributeToCreate>();
        }
    }
}