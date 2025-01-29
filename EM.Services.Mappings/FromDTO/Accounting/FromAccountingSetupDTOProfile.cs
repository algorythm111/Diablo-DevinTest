using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// AccountingSetupDTO to AccountingSetup
    /// </summary>
    public class FromAccountingSetupDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>

        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AccountingSetupDTO, AccountingSetup>()
                .ForMember(dest => dest.Pre123RForfeitureMethod, src => src.ResolveUsing(x => ReverseAccountingEnumMapping.MapPre123RForfeitureMethod(x.Pre123RForfeitureMethod)))
                .ForMember(dest => dest.TransitionMethod, src => src.ResolveUsing(x => ReverseAccountingEnumMapping.MapTransitionMethod(x.TransitionMethod)))
                .ForMember(dest => dest.CalculatedValueMethod, src => src.ResolveUsing(x => ReverseAccountingEnumMapping.MapPreAdoptionExpenseMethod(x.CalculatedValueMethod)))
                .ForMember(dest => dest.ApicPoolCalculationMethod, src => src.ResolveUsing(x => ReverseAccountingEnumMapping.MapApicPoolCalculationMethod(x.ApicPoolCalculationMethod)))
                .ForMember(dest => dest.DtaTaxReversalAsOf, src => src.ResolveUsing(x => ReverseAccountingEnumMapping.MapDTAReversalCalculation(x.DtaTaxReversalAsOf)))
                .ForMember(dest => dest.ForfeitureMethod, src => src.ResolveUsing(x => ReverseAccountingEnumMapping.MapForfeitureMethod(x.ForfeitureMethod)))
                .IgnoreAllNonExisting();

        }
    }
}