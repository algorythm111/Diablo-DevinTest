using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate.Overrides
{
    /// <summary>
    /// ForfeitureRateOverrideUpdateDTO to ForfeitureRateOverrideUpdate
    /// </summary>
    public class FromForfeitureRateOverrideUpdateDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ForfeitureRateOverrideUpdateDTO, ForfeitureRateOverrideUpdate>();       
        }
    }
}
