using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.DTO.BulkAccountingUpdate.Override;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate
{
    public class FromFairValueDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FairValueDTO, FairValueOverride>();
        }
    }
}
