using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using EM.DTO.BulkAccountingUpdate.Override.FairValueOverride;
using EM.Entities.Helpers;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate.Overrides
{
    /// <summary>
    /// FairValueOverrideUpdateDTO to FairValueOverrideUpdate
    /// </summary>
    public class FromFairValueOverrideUpdateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FairValueOverrideUpdateDTO, FairValueOverrideUpdate>()
            .ForMember(dest => dest.AccountingStandard, src => {
                src.PreCondition(x => !string.IsNullOrWhiteSpace(x.AccountingStandard));
                src.ResolveUsing(x => BulkAccountingEnumTranslator.MapAccountingStandard(x.AccountingStandard)); 
            });
        }
    }
}
