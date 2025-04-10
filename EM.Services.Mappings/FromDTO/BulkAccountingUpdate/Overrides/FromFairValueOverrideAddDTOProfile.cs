using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using EM.DTO.BulkAccountingUpdate.Override.FairValueOverride;
using EM.Entities.Helpers;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate.Overrides
{
    /// <summary>
    /// FairValueOverrideAddDTO to FairValueOverrideAdd
    /// </summary>
    public class FromFairValueOverrideAddDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FairValueOverrideAddDTO, FairValueOverrideAdd>()
            .ForMember(dest => dest.AccountingStandard, src => {
                src.PreCondition(x => !string.IsNullOrWhiteSpace(x.AccountingStandard));
                src.ResolveUsing(x => BulkAccountingEnumTranslator.MapAccountingStandard(x.AccountingStandard));
            });
        }
    }
}
