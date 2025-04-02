using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate.Overrides
{
    public class FromForfeitureRateOverrideCreateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ForfeitureRateOverideCreateDTO,ForfeitureRateOverrideCreate>();
        }
    }
}
