using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// FiscalPeriodDTO to FiscalPeriod
    /// </summary>
    public class FromFiscalPeriodDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FiscalPeriodDTO, FiscalPeriod>()
                .ForMember(dest => dest.FiscalPeriodFrequency, src => src.ResolveUsing(x => ReverseAccountingEnumMapping.MapFiscalPeriodFrequency(x.FiscalPeriodFrequency))).IgnoreAllNonExisting();
        }
    }
}